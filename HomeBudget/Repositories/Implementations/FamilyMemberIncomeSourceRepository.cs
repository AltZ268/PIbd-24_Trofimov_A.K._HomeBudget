using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Repositories.Implementations
{
	public class FamilyMemberIncomeSourceRepository : IFamilyMemberIncomeSourceRepository
	{
		private readonly DataContext _context;

		public FamilyMemberIncomeSourceRepository(DataContext context)
		{
			_context = context;
		}

		public IEnumerable<FamilyMemberIncomeSourse> ReadFamilyMemberIncomeSources()
		{
			return _context.FamilyMemberIncomeSourses.AsNoTracking().ToList();
		}

		public void CreateFamilyMemberIncomeSource(FamilyMemberIncomeSourse familyMemberIncomeSourse)
		{
			var entity = FamilyMemberIncomeSourse.CreateElement(0, familyMemberIncomeSourse.IncomeSourseId, familyMemberIncomeSourse.FamilyMemberId);

			_context.FamilyMemberIncomeSourses.Add(entity);
			_context.SaveChanges();
		}
	}
}