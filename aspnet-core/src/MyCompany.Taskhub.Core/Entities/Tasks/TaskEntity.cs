using Abp.Domain.Entities.Auditing;
using Abp.Timing;
using Microsoft.EntityFrameworkCore;
using MyCompany.Taskhub.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyCompany.Taskhub.Entities.Tasks
{
    [Table("AppTasks")]
    [Index(nameof(Status), nameof(DueDate))]
    [Index(nameof(Title))]
    public class TaskEntity : FullAuditedEntity<Guid>
    {

        // -------- Núcleo --------
        [Required, StringLength(180)]
        public string Title { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        [StringLength(4000)]
        public string AcceptanceCriteria { get; set; }

        // Contexto de negócio (ajuda a IA a entender o cenário)
        [StringLength(1000)]
        public string DomainContext { get; set; }

        // Estado e priorização base
        [Required]
        public StatusKind Status { get; private set; } = StatusKind.Backlog;

        [Required]
        public PriorityKind Priority { get; set; } = PriorityKind.Medium;

        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }

        [Precision(9, 2)]
        public decimal? EstimateHours { get; set; }

        public int? StoryPoints { get; set; }

        // Labels simples (CSV: "export;csv;onboarding")
        [StringLength(1024)]
        public string LabelsCsv { get; set; }

        [NotMapped]
        public IReadOnlyList<string> Labels =>
            string.IsNullOrWhiteSpace(LabelsCsv)
                ? Array.Empty<string>()
                : LabelsCsv.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // -------- Campos “IA geral” (opcionais, úteis para RAG/insights) --------
        [StringLength(2000)]
        public string AiSummary { get; set; }

        [StringLength(512)]
        public string AiTopics { get; set; }   // "csv;export;hiring"

        public DateTime? AiUpdatedAt { get; set; }

        // Quando conteúdo mudar, marcar para reprocesso (pode acionar job)
        public bool AiNeedsReview { get; set; } = true;

        // -------- Prioridade por IA (foco do seu demo) --------
        // Score (maior = mais prioritária). Nullable: quando ainda não calculado.
        public double? AiPriorityScore { get; private set; }

        // Posição ordenada retornada pelo SK (1 = topo)
        public int? AiPriorityRank { get; private set; }

        [StringLength(1000)]
        public string AiPriorityReason { get; private set; } // texto curto explicando o porquê

        public DateTime? AiPriorityUpdatedAt { get; private set; }

        // -------- Computados --------
        [NotMapped]
        public bool IsOverdue =>
            DueDate.HasValue && Status != StatusKind.Done && Clock.Now > DueDate.Value;

        [NotMapped]
        public string AiSearchText =>
            $"{Title}\n{Description}\n{AcceptanceCriteria}\n{DomainContext}\n{LabelsCsv}";

        // -------- Regras de domínio --------
        public void MoveTo(StatusKind newStatus)
        {
            if (Status != newStatus)
            {
                Status = newStatus;
                AiNeedsReview = true; // status mudou -> provável reavaliação/priorização
            }
        }

        public void UpdateContent(
            string title,
            string description,
            string acceptanceCriteria,
            string domainContext,
            string labelsCsv)
        {
            title = (title ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", nameof(title));

            Title = title;
            Description = description?.Trim();
            AcceptanceCriteria = acceptanceCriteria?.Trim();
            DomainContext = domainContext?.Trim();
            LabelsCsv = NormalizeLabels(labelsCsv);

            AiNeedsReview = true; // conteúdo mudou -> reprocessar IA
        }

        public void SetAiPriority(double score, int rank, string reason)
        {
            AiPriorityScore = score;
            AiPriorityRank = rank;
            AiPriorityReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
            AiPriorityUpdatedAt = Clock.Now;
        }

        public void ClearAiPriority()
        {
            AiPriorityScore = null;
            AiPriorityRank = null;
            AiPriorityReason = null;
            AiPriorityUpdatedAt = null;
        }

        private static string NormalizeLabels(string labelsCsv)
        {
            if (string.IsNullOrWhiteSpace(labelsCsv)) return null;
            var parts = labelsCsv.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return parts.Length == 0 ? null : string.Join(';', parts);
        }


    }
}
