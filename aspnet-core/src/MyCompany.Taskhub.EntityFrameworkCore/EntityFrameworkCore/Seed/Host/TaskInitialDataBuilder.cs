using Abp.Timing;
using MyCompany.Taskhub.Entities.Tasks;
using MyCompany.Taskhub.EntityFrameworkCore;
using System.Linq;

namespace MyCompany.Taskhub.Migrations.Seed.Host
{
    public class TaskInitialDataBuilder
    {
        private readonly TaskhubDbContext _context;

        public TaskInitialDataBuilder(TaskhubDbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            // Idempotência: se já houver tasks, não cria novamente
            if (_context.Tasks.Any())
                return;

            var today = Clock.Now.Date;

            var tasks = new[]
            {
                new TaskEntity { Title="Exportar CSV de aprovados do mês", Description="Gerar CSV do período corrente.", AcceptanceCriteria="Colunas corretas; arquivo salvo.", Priority=Enums.PriorityKind.High, Status=Enums.StatusKind.Backlog, StartDate=today, DueDate=today.AddDays(5), EstimateHours=(decimal?)4.5, StoryPoints=3, LabelsCsv="export;csv;onboarding;auditoria" },
                new TaskEntity { Title="Conciliar documentos pendentes (admissão)", Description="Notificar responsáveis e atualizar status.", AcceptanceCriteria="Lista por candidato; notificação enviada.", Priority=Enums.PriorityKind.Critical, Status=Enums.StatusKind.InProgress, StartDate=today.AddDays(-1), DueDate=today.AddDays(2), EstimateHours=3, StoryPoints=2, LabelsCsv="docs;onboarding;pendencias;slas" },
                new TaskEntity { Title="Provisionar acessos (AD/Email/HRIS)", Description="Criar contas para novos colaboradores.", AcceptanceCriteria="AD, e-mail e HRIS ativos.", Priority=Enums.PriorityKind.High, Status=Enums.StatusKind.Backlog, StartDate=today.AddDays(1), DueDate=today.AddDays(6), EstimateHours=(decimal ?) 5.5, StoryPoints=3, LabelsCsv="acessos;ad;email;hris;onboarding" },
                new TaskEntity { Title="Preparar kit de equipamentos", Description="Reservar laptop e periféricos.", AcceptanceCriteria="Inventário atualizado; termo assinado.", Priority=Enums.PriorityKind.Medium, Status=Enums.StatusKind.Backlog, StartDate=today, DueDate=today.AddDays(4), EstimateHours=2, StoryPoints=2, LabelsCsv="equipamentos;it;inventario;onboarding" },
                new TaskEntity { Title="Padronizar labels de tasks", Description="Unificar nomenclatura de labels.", AcceptanceCriteria="Mapa de labels; duplicatas removidas.", Priority=Enums.PriorityKind.Low, Status=Enums.StatusKind.Backlog, StartDate=today, DueDate=today.AddDays(10), EstimateHours=2, StoryPoints=1, LabelsCsv="housekeeping;labels;governanca" },
                new TaskEntity { Title="Revisar mensagens de validação (frontend)", Description="Melhorar textos pt-BR.", AcceptanceCriteria="Mensagens consistentes e claras.", Priority=Enums.PriorityKind.Low, Status=Enums.StatusKind.Backlog, StartDate=today.AddDays(1), DueDate=today.AddDays(7), EstimateHours=2, StoryPoints=1, LabelsCsv="ux;validacao;i18n" },
                new TaskEntity { Title="Atualizar README do módulo de Tasks", Description="Incluir build, NSwag e exemplos.", AcceptanceCriteria="Seções atualizadas + exemplos cURL.", Priority=Enums.PriorityKind.Low, Status=Enums.StatusKind.Backlog, StartDate=today, DueDate=today.AddDays(8), EstimateHours=(decimal ?) 1.5, StoryPoints=1, LabelsCsv="docs;readme;proxies" },
                new TaskEntity { Title="Criar relatório de status semanal", Description="Resumo de progresso das tasks.", AcceptanceCriteria="Relatório PDF/CSV disponível.", Priority=Enums.PriorityKind.Medium, Status=Enums.StatusKind.Backlog, StartDate=today, DueDate=today.AddDays(3), EstimateHours=3, StoryPoints=2, LabelsCsv="report;status;semanal" },
                new TaskEntity { Title="Ajustar sort da grid", Description="Habilitar multi-coluna na lista.", AcceptanceCriteria="Ordenação previsível e salva.", Priority=Enums.PriorityKind.Low, Status=Enums.StatusKind.InProgress, StartDate=today.AddDays(-2), DueDate=today.AddDays(1), EstimateHours=1, StoryPoints=1, LabelsCsv="frontend;grid;sorting" },
                new TaskEntity { Title="Integração com calendário (POC)", Description="Agendar due dates críticos.", AcceptanceCriteria="Eventos criados para Critical.", Priority=Enums.PriorityKind.Medium, Status=Enums.StatusKind.Backlog, StartDate=today.AddDays(2), DueDate=today.AddDays(9), EstimateHours=4, StoryPoints=3, LabelsCsv="poc;calendar;critical" },
            };

            _context.Tasks.AddRange(tasks);
            _context.SaveChanges();
        }
    }
}
