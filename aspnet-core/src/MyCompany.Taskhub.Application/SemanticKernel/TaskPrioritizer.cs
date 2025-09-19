using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Timing;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel.ChatCompletion;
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
                priority = (int)t.Priority,  // 0..3
                status = (int)t.Status,      // 0..4
                dueDate = t.DueDate?.ToString("yyyy-MM-dd"),
                estimateHours = t.EstimateHours,
                score = Score(t)             // dica pro modelo
            }).ToList();

            // 3) Prompt compacto + saída JSON
            var sys = @"Você é um assistente técnico. Reordene tasks pensando em impacto/urgência.
Considere: Priority (0=Low,1=Medium,2=High,3=Critical), Status (0=Backlog,1=InProgress,2=Blocked,3=Done,4=Canceled),
vencimento (dueDate, priorize atrasadas/mais próximas) e score sugerido.
Responda SOMENTE JSON válido: { ""items"": [ { ""id"": ""GUID"", ""rank"": 1, ""reason"": ""texto curto"", ""score"": number } ] }.";

            var user = $@"Tarefas para priorizar (máx {compact.Count}):
{JsonSerializer.Serialize(compact, new JsonSerializerOptions { WriteIndented = false })}";

            var history = new ChatHistory();
            history.AddSystemMessage(sys);
            history.AddUserMessage(user);

            var reply = await _chat.GetChatMessageContentAsync(history);
            var json = reply.Content?.Trim();
            if (string.IsNullOrWhiteSpace(json)) return 0;

            // 4) Parse seguro
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            itemsWrapper parsed;
            try
            {
                parsed = JsonSerializer.Deserialize<itemsWrapper>(json, opts);
            }
            catch
            {
                // fallback: tenta extrair primeiro objeto JSON
                var start = json.IndexOf('{'); var end = json.LastIndexOf('}');
                if (start >= 0 && end > start) parsed = JsonSerializer.Deserialize<itemsWrapper>(json[start..(end + 1)], opts);
                else return 0;
            }
            if (parsed?.Items == null || parsed.Items.Count == 0) return 0;

            // 5) Persistência
            var byId = tasks.ToDictionary(t => t.Id);
            int applied = 0;
            foreach (var item in parsed.Items.OrderBy(i => i.Rank))
            {
                if (!byId.TryGetValue(item.Id, out var t)) continue;
                var score = item.Score ?? Score(t); // se o modelo não devolver score, use o nosso
                t.SetAiPriority(score, item.Rank, item.Reason);
                applied++;
            }

            if (applied > 0) await _repo.GetDbContext().SaveChangesAsync();
            return applied;

        }

        // Tipos auxiliares (internos à classe para manter "uma classe" no projeto)
        private sealed class itemsWrapper
        {
            [JsonPropertyName("items")] public List<item> Items { get; set; } = new();
        }
        private sealed class item
        {
            [JsonPropertyName("id")] public Guid Id { get; set; }
            [JsonPropertyName("rank")] public int Rank { get; set; }
            [JsonPropertyName("reason")] public string Reason { get; set; }
            [JsonPropertyName("score")] public double? Score { get; set; }
        }

    }
}
