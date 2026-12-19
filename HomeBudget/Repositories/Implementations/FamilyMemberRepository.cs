using HomeBudget.Entities;
using HomeBudget.Enums;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Repositories.Implementations
{
	public class FamilyMemberRepository : IFamilyMemberRepository
	{
		private readonly DataContext _context;

		public FamilyMemberRepository(DataContext context)
		{
			_context = context;
		}

		public IEnumerable<FamilyMember> ReadFamilyMembers()
		{
			return _context.FamilyMembers.AsNoTracking().Include(x => x.FamilyMemberIncomeSourses).ToList();
		}

		public FamilyMember ReadFamilyMemberById(int id)
		{
			return _context.FamilyMembers.AsNoTracking().Include(x => x.FamilyMemberIncomeSourses).FirstOrDefault(x => x.Id == id) ?? FamilyMember.CreateEntity(0, string.Empty, [], Preferences.Нет);
		}

		public void CreateFamilyMember(FamilyMember familyMember)
		{
			var entity = FamilyMember.CreateEntity(0, familyMember.Name, familyMember.FamilyMemberIncomeSourses.Select(x => FamilyMemberIncomeSourse.CreateElement(0, x.IncomeSourseId)), familyMember.Preferences);

			_context.FamilyMembers.Add(entity);
			_context.SaveChanges();
		}

		public void UpdateFamilyMember(FamilyMember familyMember)
		{
			var existing = _context.FamilyMembers.Include(x => x.FamilyMemberIncomeSourses).FirstOrDefault(x => x.Id == familyMember.Id);

			if (existing is null)
			{
				return;
			}

			_context.Entry(existing).CurrentValues.SetValues(familyMember);

			_context.FamilyMemberIncomeSourses.RemoveRange(existing.FamilyMemberIncomeSourses);
			existing.FamilyMemberIncomeSourses.Clear();

			foreach (var source in familyMember.FamilyMemberIncomeSourses)
			{
				existing.FamilyMemberIncomeSourses.Add(FamilyMemberIncomeSourse.CreateElement(0, source.IncomeSourseId, existing.Id));
			}

			_context.SaveChanges();
		}

		public void DeleteFamilyMember(int id)
		{
			var existing = _context.FamilyMembers.Find(id);

			if (existing is null)
			{
				return;
			}

			_context.FamilyMembers.Remove(existing);
			_context.SaveChanges();
		}
	}
}