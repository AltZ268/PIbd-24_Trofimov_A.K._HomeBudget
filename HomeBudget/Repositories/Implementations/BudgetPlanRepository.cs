using HomeBudget.Entities;
using HomeBudget.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static Unity.Storage.RegistrationSet;

namespace HomeBudget.Repositories.Implementations
{
	public class BudgetPlanRepository : IBudgetPlanRepository
	{
		private readonly DataContext _context;

		private readonly ILogger<BudgetPlanRepository> _logger;

		public BudgetPlanRepository(DataContext context, ILogger<BudgetPlanRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public IEnumerable<BudgetPlan> ReadBudgetPlans(DateTime? dateFrom = null, DateTime? dateTo = null, BudgetStatus? budgetStatus = null)
		{
			_logger.LogInformation("Чтение списка планов бюджета");
			var query = _context.BudgetPlans.AsNoTracking().AsQueryable();
			if (dateFrom.HasValue)
			{
				query = query.Where(x => x.StartingDate >= dateFrom.Value);
			}
			if (dateTo.HasValue)
			{
				query = query.Where(x => x.EndingDate <= dateTo.Value);
			}
			if (budgetStatus.HasValue)
			{
				query = query.Where(x => x.Status == budgetStatus.Value);
			}
			_logger.LogInformation("Получено планов бюджета: {Count}", query.Count<BudgetPlan>());
			return query.ToList();
		}

		public BudgetPlan ReadBudgetPlanById(int id)
		{
			_logger.LogInformation("Чтение плана бюджета по Id={Id}", id);
			return _context.BudgetPlans.AsNoTracking().FirstOrDefault(x => x.Id == id) ?? BudgetPlan.CreateOperation(0, 0, 0, DateTime.Now, DateTime.Now, BudgetStatus.WorkInProgress);
		}

		public void CreateBudgetPlan(BudgetPlan budgetPlan)
		{
			_logger.LogInformation("Создание плана бюджета: TotalRevenue={TotalRevenue}, TotalExpences={TotalExpences}, Status={Status}, StartingDate={StartingDate}, EndingDate={EndingDate}", budgetPlan.TotalRevenue, budgetPlan.TotalExpences, budgetPlan.Status, budgetPlan.StartingDate, budgetPlan.EndingDate);
			try
			{
				var entity = BudgetPlan.CreateOperation(0, budgetPlan.TotalExpences, budgetPlan.TotalRevenue, budgetPlan.StartingDate, budgetPlan.EndingDate, budgetPlan.Status);
				_context.BudgetPlans.Add(entity);
				_context.SaveChanges();
				_logger.LogInformation("План бюджета создан: Id={Id}", entity.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при создании источника дохода");
				throw;
			}
		}

		public void UpdateBudgetPlan(BudgetPlan budgetPlan)
		{
			_logger.LogInformation("Изменение плана бюджета: Id={Id}, TotalRevenue={TotalRevenue}, TotalExpences={TotalExpences}, Status={Status}, StartingDate={StartingDate}, EndingDate={EndingDate}", budgetPlan.Id, budgetPlan.TotalRevenue, budgetPlan.TotalExpences, budgetPlan.Status, budgetPlan.StartingDate, budgetPlan.EndingDate);
			try
			{
				var existing = _context.BudgetPlans.FirstOrDefault(x => x.Id == budgetPlan.Id);
				if (existing is null)
				{
					_logger.LogWarning("План бюджета с Id={Id} не найден", budgetPlan.Id);
					return;
				}
				_context.Entry(existing).CurrentValues.SetValues(budgetPlan);
				_context.SaveChanges();
				_logger.LogInformation("План бюджета изменён: Id={Id}", budgetPlan.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при изменении плана бюджета Id={Id}", budgetPlan.Id);
				throw;
			}

		}
	}
}