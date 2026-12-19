using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Repositories.Implementations
{
	public class ExpencesAndRevenuesRepository : IExpencesAndRevenuesRepository
	{
		private readonly DataContext _context;

		public ExpencesAndRevenuesRepository(DataContext context)
		{
			_context = context;
		}

		public IEnumerable<ExpencesAndRevenues> ReadExpencesAndRevenues(DateTime? dateFrom = null, DateTime? dateTo = null, int? incomeFrom = null, int? incomeTo = null, int? familyMemberId = null, int? budgetPlanId = null)
		{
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

			return query.ToList();
		}

		public void CreateExpencesAndRevenues(ExpencesAndRevenues expencesAndRevenues)
		{
			var entity = ExpencesAndRevenues.CreateOperation(0, expencesAndRevenues.Income, expencesAndRevenues.FamilyMemberId, expencesAndRevenues.Description, expencesAndRevenues.BudgetPlanId);

			_context.ExpencesAndRevenues.Add(entity);
			_context.SaveChanges();
		}
	}
}