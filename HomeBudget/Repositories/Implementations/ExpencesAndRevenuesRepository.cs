using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Repositories.Implementations
{
	public class ExpencesAndRevenuesRepository : IExpencesAndRevenuesRepository
	{
		private readonly DataContext _context;

		private readonly ILogger<ExpencesAndRevenuesRepository> _logger;

		public ExpencesAndRevenuesRepository(DataContext context, ILogger<ExpencesAndRevenuesRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public IEnumerable<ExpencesAndRevenues> ReadExpencesAndRevenues(DateTime? dateFrom = null, DateTime? dateTo = null, int? incomeFrom = null, int? incomeTo = null, int? familyMemberId = null, int? budgetPlanId = null)
		{
			_logger.LogInformation("Чтение списка доходов и расходов");
			var query = _context.ExpencesAndRevenues.AsNoTracking().AsQueryable();
			if (dateFrom.HasValue)
			{
				query = query.Where(x => x.Date >= dateFrom.Value);
			}
			if (dateTo.HasValue)
			{
				query = query.Where(x => x.Date <= dateTo.Value);
			}
			if (incomeFrom.HasValue)
			{
				query = query.Where(x => x.Income >= incomeFrom.Value);
			}
			if (incomeTo.HasValue)
			{
				query = query.Where(x => x.Income <= incomeTo.Value);
			}
			if (familyMemberId.HasValue)
			{
				query = query.Where(x => x.FamilyMemberId == familyMemberId.Value);
			}
			if (budgetPlanId.HasValue)
			{
				query = query.Where(x => x.BudgetPlanId == budgetPlanId.Value);
			}
			_logger.LogInformation("Получено операций доходов и расходов: {Count}", query.Count<ExpencesAndRevenues>());
			return query.ToList();
		}

		public void CreateExpencesAndRevenues(ExpencesAndRevenues expencesAndRevenues)
		{
			_logger.LogInformation("Создание операции дохода/расхода: Income={Income}, FamilyMemberId={FamilyMemberId}, BudgetPlanId={BudgetPlanId}, Date={Date}, Decription={Description}", expencesAndRevenues.Income, expencesAndRevenues.FamilyMemberId, expencesAndRevenues.BudgetPlanId, expencesAndRevenues.Date, expencesAndRevenues.Description);
			try
			{
				var entity = ExpencesAndRevenues.CreateOperation(0, expencesAndRevenues.Income, expencesAndRevenues.FamilyMemberId, expencesAndRevenues.Description, expencesAndRevenues.BudgetPlanId);
				_context.ExpencesAndRevenues.Add(entity);
				_context.SaveChanges();
				_logger.LogInformation("Операция дохода/расхода создана: Id={Id}", entity.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при создании операции дохода/расхода");
				throw;
			}
		}
	}
}