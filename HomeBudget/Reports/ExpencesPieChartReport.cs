using HomeBudget.Reports.Builders;
using HomeBudget.Repositories;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Reports
{
    public class ExpensesPieChartReport
    {
        private readonly IExpencesAndRevenuesRepository _operationsRepository;
        private readonly IFamilyMemberRepository _familyMemberRepository;
        private readonly ILogger<ExpensesPieChartReport> _logger;

        public ExpensesPieChartReport(
            IExpencesAndRevenuesRepository operationsRepository,
            IFamilyMemberRepository familyMemberRepository,
            ILogger<ExpensesPieChartReport> logger)
        {
            _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
            _familyMemberRepository = familyMemberRepository ?? throw new ArgumentNullException(nameof(familyMemberRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Create(string filePath, DateTime date)
        {
            _logger.LogInformation("Формирование диаграммы расходов: файл={FilePath}, дата={Date:dd.MM.yyyy}", filePath, date);
            try
            {
                var from = date.Date;
                var to = date.Date.AddDays(1).AddTicks(-1);
                var members = _familyMemberRepository.ReadFamilyMembers().ToDictionary(x => x.Id, x => x.Name);
                var expenses = _operationsRepository.ReadExpencesAndRevenues(from, to).Where(x => x.Income < 0).ToList();
                if (expenses.Count == 0)
                {
                    throw new InvalidOperationException("Нет расходов за выбранную дату");
                }
                var data = expenses.GroupBy(x => x.FamilyMemberId).Select(g => (Label: members.ContainsKey(g.Key) ? members[g.Key] : $"Id {g.Key}", Value: (double)-g.Sum(x => x.Income))).OrderByDescending(x => x.Value).ToList();
                var total = expenses.Sum(x => -x.Income);
                new PdfBuilder().AddHeader("Расходы по членам семьи").AddText($"Дата: {date:dd.MM.yyyy}").AddText($"Общая сумма расходов: {total}").AddPieChart("Распределение расходов", data).Save(filePath);
                _logger.LogInformation("Диаграмма расходов сформирована: {FilePath}, операций={Operations}, членов семьи={Members}, сумма={Total}", filePath, expenses.Count, data.Count, total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании диаграммы расходов: {FilePath}", filePath);
                throw;
            }
        }
    }
}