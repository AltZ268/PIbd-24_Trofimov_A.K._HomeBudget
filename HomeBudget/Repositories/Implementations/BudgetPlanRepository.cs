using HomeBudget.Entities;
using HomeBudget.Enums;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Repositories.Implementations
{
	public class BudgetPlanRepository : IBudgetPlanRepository
	{
		private readonly DataContext _context;

		public BudgetPlanRepository(DataContext context)
		{
			_context = context;
		}

		public IEnumerable<BudgetPlan> ReadBudgetPlans(DateTime? dateFrom = null, DateTime? dateTo = null, BudgetStatus? budgetStatus = null)
		{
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

			return query.ToList();
		}

		public BudgetPlan ReadBudgetPlanById(int id)
		{
			return _context.BudgetPlans.AsNoTracking().FirstOrDefault(x => x.Id == id) ?? BudgetPlan.CreateOperation(0, 0, 0, DateTime.Now, DateTime.Now, BudgetStatus.WorkInProgress);
		}

		public void CreateBudgetPlan(BudgetPlan budgetPlan)
		{
			var entity = BudgetPlan.CreateOperation(0, budgetPlan.TotalExpences, budgetPlan.TotalRevenue, budgetPlan.StartingDate, budgetPlan.EndingDate, budgetPlan.Status);

			_context.BudgetPlans.Add(entity);
			_context.SaveChanges();
		}

		public void UpdateBudgetPlan(BudgetPlan budgetPlan)
		{
			var existing = _context.BudgetPlans.FirstOrDefault(x => x.Id == budgetPlan.Id);

			if (existing is null)
			{
				return;
			}

			_context.Entry(existing).CurrentValues.SetValues(budgetPlan);
			_context.SaveChanges();
		}
	}
}