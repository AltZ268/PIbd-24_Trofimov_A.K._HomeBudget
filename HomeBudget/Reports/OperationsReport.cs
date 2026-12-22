using HomeBudget.Reports.Builders;
using HomeBudget.Repositories;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Reports
{
    public class OperationsReport
    {
        private readonly IExpencesAndRevenuesRepository _operationsRepository;
        private readonly IBudgetPlanRepository _budgetPlanRepository;
        private readonly IFamilyMemberRepository _familyMemberRepository;
        private readonly ILogger<OperationsReport> _logger;

        public OperationsReport(
            IExpencesAndRevenuesRepository operationsRepository,
            IBudgetPlanRepository budgetPlanRepository,
            IFamilyMemberRepository familyMemberRepository,
            ILogger<OperationsReport> logger)
        {
            _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
            _budgetPlanRepository = budgetPlanRepository ?? throw new ArgumentNullException(nameof(budgetPlanRepository));
            _familyMemberRepository = familyMemberRepository ?? throw new ArgumentNullException(nameof(familyMemberRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Create(string filePath, int familyMemberId, DateTime dateFrom, DateTime dateTo)
        {
            _logger.LogInformation(
                "Формирование отчёта по операциям: файл={FilePath}, FamilyMemberId={FamilyMemberId}, период {DateFrom:dd.MM.yyyy}-{DateTo:dd.MM.yyyy}",
                filePath, familyMemberId, dateFrom, dateTo);

            try
            {
                if (dateFrom.Date > dateTo.Date)
                {
                    throw new InvalidOperationException("Дата начала периода позже даты окончания");
                }

                var from = dateFrom.Date;
                var to = dateTo.Date.AddDays(1).AddTicks(-1);

                var familyMember = _familyMemberRepository.ReadFamilyMemberById(familyMemberId);

                var operations = _operationsRepository
                    .ReadExpencesAndRevenues(from, to, familyMemberId: familyMemberId)
                    .OrderBy(x => x.Date)
                    .ToList();

                if (operations.Count == 0)
                {
                    throw new InvalidOperationException("Нет операций за выбранный период");
                }

                var planIds = operations.Select(x => x.BudgetPlanId).Distinct().ToList();
                var plans = _budgetPlanRepository.ReadBudgetPlans()
                    .Where(x => planIds.Contains(x.Id))
                    .OrderBy(x => x.StartingDate)
                    .ToList();

                var rows = new List<object?[]>();

                rows.AddRange(operations.Select(x => new object?[]
                {
                    x.Date.ToString("dd.MM.yyyy"),
                    "Операция",
                    x.Description,
                    x.Income > 0 ? x.Income : (int?)null,
                    x.Income < 0 ? -x.Income : (int?)null,
                    null,
                    null
                }));

                rows.AddRange(plans.Select(x => new object?[]
                {
                    x.StartingDate.ToString("dd.MM.yyyy"),
                    "План бюджета",
                    $"Период {x.StartingDate:dd.MM.yyyy}-{x.EndingDate:dd.MM.yyyy}, статус: {x.Status}",
                    null,
                    null,
                    x.TotalRevenue,
                    x.TotalExpences
                }));

                var totalIncome = operations.Where(x => x.Income > 0).Sum(x => x.Income);
                var totalExpense = -operations.Where(x => x.Income < 0).Sum(x => x.Income);
                var totalPlanRevenue = plans.Sum(x => x.TotalRevenue);
                var totalPlanExpense = plans.Sum(x => x.TotalExpences);

                using var builder = new ExcelBuilder(filePath);
                builder
                    .AddHeader("Отчёт по операциям")
                    .AddText($"Член семьи: {familyMember.Name}")
                    .AddText($"Период: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}")
                    .AddTable(
                        new[] { "Дата", "Вид", "Описание", "Доход", "Расход", "План доходов", "План расходов" },
                        rows,
                        new double[] { 12, 18, 45, 14, 14, 16, 16 })
                    .AddTotalRow(new object?[]
                    {
                        "Итого", "", "",
                        totalIncome, totalExpense, totalPlanRevenue, totalPlanExpense
                    })
                    .Save();

                _logger.LogInformation(
                    "Отчёт по операциям сформирован: {FilePath}, операций={Operations}, планов={Plans}, доход={Income}, расход={Expense}",
                    filePath, operations.Count, plans.Count, totalIncome, totalExpense);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчёта по операциям: {FilePath}", filePath);
                throw;
            }
        }
    }
}