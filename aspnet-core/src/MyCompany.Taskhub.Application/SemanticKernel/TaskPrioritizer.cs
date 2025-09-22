using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Timing;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using MyCompany.Taskhub.Entities.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.SemanticKernel
{
    /// <summary>
    /// Serviço enxuto que usa Semantic Kernel para ranquear Tasks por prioridade.
    /// - Entrada: lista de IDs (ou null para pegar as mais recentes).
    /// - Saída: persiste Rank/Score/Reason nos próprios registros.
    /// </summary>
    public class TaskPrioritizer : ITransientDependency
    {
        private readonly IRepository<TaskEntity, Guid> _repo;
        private readonly IChatCompletionService _chat;

        public TaskPrioritizer(IRepository<TaskEntity, Guid> repo, IChatCompletionService chat)
        {
            _repo = repo;
            _chat = chat;
        }

        /// <param name="taskIds">Opcional: IDs a priorizar. Se null/empty, pega as 50 mais recentes.</param>
        /// <param name="maxItems">Limite de itens enviados ao modelo (controle de custo).</param>
        public async Task<int> PrioritizeAndPersistAsync(IEnumerable<Guid> taskIds = null, int maxItems = 50)
        {
            // 1) Coleta
            List<TaskEntity> tasks;
            if (taskIds != null && taskIds.Any())
            {
                tasks = await _repo.GetAll()
                    .Where(t => taskIds.Contains(t.Id))
                    .OrderByDescending(t => t.LastModificationTime ?? t.CreationTime)
                    .Take(maxItems)
                    .ToListAsync();
            }
            else
            {
                tasks = await _repo.GetAll()
                    .OrderByDescending(t => t.LastModificationTime ?? t.CreationTime)
                    .Take(maxItems)
                    .ToListAsync();
            }
            if (tasks.Count == 0) return 0;

            // 2) Pré-score determinístico simples (ajuda o modelo a desempatar)
            //    Maior é melhor: Critical>High>Medium>Low; InProgress>Backlog; Overdue ganha bônus; DueDate mais próxima sobe.
            double Score(TaskEntity t)
            {
                int pr = (int)t.Priority; // 0..3
                int st = (int)t.Status;   // 0..4
                double baseP = pr switch { 3 => 4, 2 => 3, 1 => 2, _ => 1 }; // Critical=4..Low=1
                double state = st switch { 1 => 1.0, 2 => 0.5, 0 => 0.2, 3 => -2, 4 => -3, _ => 0 }; // InProgress>Blocked>Backlog>Done/Canceled
                double dueBoost = t.IsOverdue ? 2.0
                                  : t.DueDate.HasValue ? Math.Max(0, 1.5 - (t.DueDate.Value - Clock.Now).TotalDays / 7.0) : 0;
                return baseP + state + dueBoost;
            }

            var compact = tasks.Select(t => new
            {
                id = t.Id,
                title = t.Title,
                priority = (int)t.Priority,
                status = (int)t.Status,
                dueDate = t.DueDate?.ToString("yyyy-MM-dd"),
                estimateHours = t.EstimateHours,
                score = Score(t)
            }).ToList();

            // 3) Prompt compacto + saída JSON
            var sys = @"Você é um assistente técnico. Reordene TODAS as tasks recebidas, SEM omitir nenhuma.
                Use exatamente os GUIDs fornecidos (não invente/transforme).
                Entrada: id(GUID), title, priority(0..3), status(0..4), dueDate, estimateHours, score (heurística).
                Responda SOMENTE JSON válido (um único objeto, sem markdown):
                { ""items"": [ { ""id"": ""GUID"", ""rank"": 1, ""reason"": ""texto curto"", ""score"": 0.0 } ] }.
                A lista ""items"" deve conter EXATAMENTE a mesma quantidade de tasks de entrada.";



            var user = $@"Tarefas para priorizar (máx {compact.Count}):
                {JsonSerializer.Serialize(compact, new JsonSerializerOptions { WriteIndented = false })}";

            var history = new ChatHistory();
            history.AddSystemMessage(sys);
            history.AddUserMessage(user);

            var count = compact.Count;
            int estimate = Math.Min(1500, 50 + 30 * count);

            var settings = new OpenAIPromptExecutionSettings
            {
                MaxTokens = estimate,
                Temperature = 0.0,
                TopP = 1.0,
                ResponseFormat = "json_object" // remova se Azure não suportar
            };
            var reply = await _chat.GetChatMessageContentAsync(history, executionSettings: settings);
            var raw = reply.Content?.Trim();

            var json = ExtractJson(raw);
            if (string.IsNullOrWhiteSpace(json))
            {
                var ordered = tasks.Select(t => new { t, s = Score(t) })
                                   .OrderByDescending(x => x.s)
                                   .ToList();
                for (int i = 0; i < ordered.Count; i++)
                    ordered[i].t.SetAiPriority(ordered[i].s, i + 1, "fallback: deterministic");

                await _repo.GetDbContext().SaveChangesAsync();
                return ordered.Count;
            }

            // 4) Parse seguro
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var parsed = TryParseOrRepair(raw);
            if (parsed?.Items == null || parsed.Items.Count == 0)
            {
                // ⬇️ fallback determinístico para não quebrar a API
                var ordered = tasks.Select(t => new { t, s = Score(t) })
                                   .OrderByDescending(x => x.s)
                                   .ToList();
                for (int i = 0; i < ordered.Count; i++)
                    ordered[i].t.SetAiPriority(ordered[i].s, i + 1, "fallback: deterministic");

                await _repo.GetDbContext().SaveChangesAsync();
                return ordered.Count;
            }
            if (parsed?.Items == null || parsed.Items.Count == 0) return 0;

            // 5) Persistência
            var byId = tasks.ToDictionary(t => t.Id);
            int applied = 0;
            foreach (var it in parsed.Items.OrderBy(i => i.Rank ?? int.MaxValue))
            {
                if (string.IsNullOrWhiteSpace(it.Id) || !Guid.TryParse(it.Id, out var gid))
                    continue; // pula id inválido

                if (!byId.TryGetValue(gid, out var t))
                    continue; // id não corresponde a nenhuma task carregada

                var score = it.Score ?? Score(t);
                var rank = it.Rank ?? (applied + 1);
                var reason = string.IsNullOrWhiteSpace(it.Reason) ? "ai: no reason provided" : it.Reason.Trim();

                t.SetAiPriority(score, rank, reason);
                applied++;
            }

            // após aplicar os itens do modelo...
            var alreadyRanked = new HashSet<Guid>(
                parsed.Items
                      .Select(i => Guid.TryParse(i.Id, out var g) ? g : Guid.Empty)
                      .Where(g => g != Guid.Empty)
            );

            // Se o modelo retornou menos itens, complete o restante
            if (alreadyRanked.Count < tasks.Count)
            {
                var rankCounter = Math.Max(1, (parsed.Items.Where(i => i.Rank.HasValue).Select(i => i.Rank!.Value).DefaultIfEmpty(0).Max()) + 1);

                foreach (var x in tasks.Where(t => !alreadyRanked.Contains(t.Id))
                                       .Select(t => new { t, s = Score(t) })
                                       .OrderByDescending(x => x.s))
                {
                    x.t.SetAiPriority(x.s, rankCounter++, "fallback: completed missing items");
                }
            }


            if (applied == 0)
            {
                // fallback determinístico
                var ordered = tasks.Select(t => new { t, s = Score(t) })
                                   .OrderByDescending(x => x.s)
                                   .ToList();
                for (int k = 0; k < ordered.Count; k++)
                    ordered[k].t.SetAiPriority(ordered[k].s, k + 1, "fallback: deterministic");
            }

            await _repo.GetDbContext().SaveChangesAsync();
            return applied == 0 ? tasks.Count : applied;

        }

        static string ExtractJson(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            // remove cercas ```...```
            if (s.StartsWith("```"))
            {
                var i = s.IndexOf('{'); var j = s.LastIndexOf('}');
                if (i >= 0 && j > i) return s.Substring(i, j - i + 1);
            }
            // se vier truncado, tenta até o último '}' válido
            var last = s.LastIndexOf('}');
            if (last > 0) return s.Substring(0, last + 1);
            return s;
        }

        private static ItemsWrapperLoose TryParseOrRepair(string raw)
        {
            var json = ExtractJson(raw);
            if (string.IsNullOrWhiteSpace(json)) return null;

            var opts = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                AllowTrailingCommas = true
            };

            // 1) tenta direto
            try { return JsonSerializer.Deserialize<ItemsWrapperLoose>(json, opts); }
            catch { /* continua */ }

            // 2) tenta recortar só o bloco { ... } externo
            var i0 = json.IndexOf('{'); var j0 = json.LastIndexOf('}');
            if (i0 >= 0 && j0 > i0)
            {
                var mid = json.Substring(i0, j0 - i0 + 1);
                try { return JsonSerializer.Deserialize<ItemsWrapperLoose>(mid, opts); }
                catch { /* continua */ }
            }

            // 3) REPARO: manter apenas os itens completos do array "items"
            var iItems = json.IndexOf("\"items\"", StringComparison.OrdinalIgnoreCase);
            if (iItems < 0) return null;
            var iBracket = json.IndexOf('[', iItems);
            if (iBracket < 0) return null;

            int depth = 0; bool inStr = false; char prev = '\0'; int lastGood = -1;
            for (int i = iBracket + 1; i < json.Length; i++)
            {
                char c = json[i];

                if (inStr)
                {
                    if (c == '"' && prev != '\\') inStr = false;
                }
                else
                {
                    if (c == '"') inStr = true;
                    else if (c == '{') depth++;
                    else if (c == '}')
                    {
                        depth--;
                        if (depth == 0) lastGood = i; // fechou um objeto item
                    }
                }
                prev = c;
            }

            if (lastGood >= 0)
            {
                var itemsContent = json.Substring(iBracket + 1, lastGood - (iBracket + 1) + 1);
                var repaired = "{ \"items\": [" + itemsContent + "] }";
                try { return JsonSerializer.Deserialize<ItemsWrapperLoose>(repaired, opts); }
                catch { /* desiste */ }
            }

            return null;
        }

        private sealed class ItemsWrapperLoose
        {
            public List<ItemLoose> Items { get; set; } = new();
        }
        private sealed class ItemLoose
        {
            public string Id { get; set; }          // <- string
            public int? Rank { get; set; }
            public string Reason { get; set; }
            public double? Score { get; set; }
            public string Title { get; set; }       // opcional (se pedir no prompt)
        }

    }
}
