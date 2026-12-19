using HomeBudget.Entities;
using HomeBudget.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Repositories.Implementations
{
	public class FamilyMemberRepository : IFamilyMemberRepository
	{
		private readonly DataContext _context;
		
		private readonly ILogger<FamilyMemberRepository> _logger;

		public FamilyMemberRepository(DataContext context, ILogger<FamilyMemberRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public IEnumerable<FamilyMember> ReadFamilyMembers()
		{
			_logger.LogInformation("Чтение списка членов семьи");
			var result = _context.FamilyMembers.AsNoTracking().Include(x => x.FamilyMemberIncomeSourses).ToList();
			_logger.LogInformation("Получено членов семьи: {Count}", result.Count);
			return result;
		}

		public FamilyMember ReadFamilyMemberById(int id)
		{
			_logger.LogInformation("Чтение члена семьи по Id={Id}", id);
			return _context.FamilyMembers.AsNoTracking().Include(x => x.FamilyMemberIncomeSourses).FirstOrDefault(x => x.Id == id) ?? FamilyMember.CreateEntity(0, string.Empty, [], Preferences.Нет);
		}

		public void CreateFamilyMember(FamilyMember familyMember)
		{
			_logger.LogInformation("Создание члена семьи: Name={Name}, Preferences={Preferences}, IncomeSources={Count}", familyMember.Name, familyMember.Preferences, familyMember.FamilyMemberIncomeSourses.Count);
			using var transaction = _context.Database.BeginTransaction();
			try
			{
				var entity = FamilyMember.CreateEntity(0, familyMember.Name, [], familyMember.Preferences);
				_context.FamilyMembers.Add(entity);
				_context.SaveChanges();
				foreach (var source in familyMember.FamilyMemberIncomeSourses)
				{
					_context.FamilyMemberIncomeSourses.Add(FamilyMemberIncomeSourse.CreateElement(0, source.IncomeSourseId, entity.Id));
				}
				_context.SaveChanges();
				transaction.Commit();
				_logger.LogInformation("Член семьи создан: Id={Id}", entity.Id);
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				_logger.LogError(ex, "Ошибка при создании члена семьи, транзакция отменена");
				throw;
			}
		}

		public void UpdateFamilyMember(FamilyMember familyMember)
		{
			_logger.LogInformation("Изменение члена семьи: Id={Id}, Name={Name}", familyMember.Id, familyMember.Name);
			using var transaction = _context.Database.BeginTransaction();
			try
			{
				var existing = _context.FamilyMembers.Include(x => x.FamilyMemberIncomeSourses).FirstOrDefault(x => x.Id == familyMember.Id);
				if (existing is null)
				{
					_logger.LogWarning("Член семьи с Id={Id} не найден", familyMember.Id);
					return;
				}
				_context.Entry(existing).CurrentValues.SetValues(familyMember);
				_context.FamilyMemberIncomeSourses.RemoveRange(existing.FamilyMemberIncomeSourses);
				existing.FamilyMemberIncomeSourses.Clear();
				_context.SaveChanges();
				foreach (var source in familyMember.FamilyMemberIncomeSourses)
				{
					_context.FamilyMemberIncomeSourses.Add(FamilyMemberIncomeSourse.CreateElement(0, source.IncomeSourseId, existing.Id));
				}
				_context.SaveChanges();
				transaction.Commit();
				_logger.LogInformation("Член семьи изменён: Id={Id}", existing.Id);
			}
			catch (Exception ex)
			{
				transaction.Rollback();
				_logger.LogError(ex, "Ошибка при изменении члена семьи Id={Id}, транзакция отменена", familyMember.Id);
				throw;
			}
		}

		public void DeleteFamilyMember(int id)
		{
			_logger.LogInformation("Удаление члена семьи: Id={Id}", id);
			try
			{
				var existing = _context.FamilyMembers.Find(id);
				if (existing is null)
				{
					_logger.LogWarning("Член семьи с Id={Id} не найден", id);
					return;
				}
				_context.FamilyMembers.Remove(existing);
				_context.SaveChanges();
				_logger.LogInformation("Член семьи удалён: Id={Id}", id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при удалении члена семьи Id={Id}", id);
				throw;
			}
		}
	}
}