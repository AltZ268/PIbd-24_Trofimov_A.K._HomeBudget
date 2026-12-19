using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Repositories.Implementations
{
	public class IncomeSourceRepository : IIncomeSourceRepository
	{
		private readonly DataContext _context;

		public IncomeSourceRepository(DataContext context)
		{
			_context = context;
		}

		public IEnumerable<IncomeSource> ReadIncomeSources()
		{
			return _context.IncomeSources.AsNoTracking().ToList();
		}

		public IncomeSource ReadIncomeSourceById(int id)
		{
			return _context.IncomeSources.AsNoTracking().FirstOrDefault(x => x.Id == id)
				?? IncomeSource.CreateEntity(0, string.Empty);
		}

		public void CreateIncomeSource(IncomeSource incomeSource)
		{
			_context.IncomeSources.Add(IncomeSource.CreateEntity(0, incomeSource.Type));
			_context.SaveChanges();
		}

		public void UpdateIncomeSource(IncomeSource incomeSource)
		{
			var existing = _context.IncomeSources.FirstOrDefault(x => x.Id == incomeSource.Id);

			if (existing is null)
			{
				return;
			}

			_context.Entry(existing).CurrentValues.SetValues(incomeSource);
			_context.SaveChanges();
		}

		public void DeleteIncomeSource(int id)
		{
			var existing = _context.IncomeSources.Find(id);

			if (existing is null)
			{
				return;
			}

			_context.IncomeSources.Remove(existing);
			_context.SaveChanges();
		}
	}
}