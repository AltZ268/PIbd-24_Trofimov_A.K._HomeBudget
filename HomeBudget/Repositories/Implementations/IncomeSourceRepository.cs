using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Repositories.Implementations
{
	public class IncomeSourceRepository : IIncomeSourceRepository
	{
		private readonly DataContext _context;
		
		private readonly ILogger<IncomeSourceRepository> _logger;

		public IncomeSourceRepository(DataContext context, ILogger<IncomeSourceRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public IEnumerable<IncomeSource> ReadIncomeSources()
		{
			_logger.LogInformation("Чтение списка источников дохода");
			var result = _context.IncomeSources.AsNoTracking().ToList();
			_logger.LogInformation("Получено источников дохода: {Count}", result.Count);
			return result;
		}

		public IncomeSource ReadIncomeSourceById(int id)
		{
			_logger.LogInformation("Чтение источника дохода по Id={Id}", id);
			return _context.IncomeSources.AsNoTracking().FirstOrDefault(x => x.Id == id) ?? IncomeSource.CreateEntity(0, string.Empty);
		}

		public void CreateIncomeSource(IncomeSource incomeSource)
		{
			_logger.LogInformation("Создание источника дохода: Type={Type}", incomeSource.Type);
			try
			{
				var entity = IncomeSource.CreateEntity(0, incomeSource.Type);
				_context.IncomeSources.Add(entity);
				_context.SaveChanges();
				_logger.LogInformation("Источник дохода создан: Id={Id}", entity.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при создании источника дохода");
				throw;
			}
		}

		public void UpdateIncomeSource(IncomeSource incomeSource)
		{
			_logger.LogInformation("Изменение источника дохода: Id={Id}, Type={Type}", incomeSource.Id, incomeSource.Type);
			try
			{
				var existing = _context.IncomeSources.FirstOrDefault(x => x.Id == incomeSource.Id);
				if (existing is null)
				{
					_logger.LogWarning("Источник дохода с Id={Id} не найден", incomeSource.Id);
					return;
				}

				_context.Entry(existing).CurrentValues.SetValues(incomeSource);
				_context.SaveChanges();
				_logger.LogInformation("Источник дохода изменён: Id={Id}", incomeSource.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при изменении источника дохода Id={Id}", incomeSource.Id);
				throw;
			}
		}

		public void DeleteIncomeSource(int id)
		{
			_logger.LogInformation("Удаление источника дохода: Id={Id}", id);
			try
			{
				var existing = _context.IncomeSources.Find(id);
				if (existing is null)
				{
					_logger.LogWarning("Источник дохода с Id={Id} не найден", id);
					return;
				}
				_context.IncomeSources.Remove(existing);
				_context.SaveChanges();
				_logger.LogInformation("Источник дохода удалён: Id={Id}", id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при удалении источника дохода Id={Id}", id);
				throw;
			}
		}
	}
}