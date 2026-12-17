using HomeBudget.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeBudget.Repositories.Implementations
{
	public class FamilyMemberIncomeSourceRepository : IFamilyMemberIncomeSourceRepository
	{
		public IEnumerable<FamilyMemberIncomeSourse> ReadFamilyMemberIncomeSources()
		{
			return [];
		}

		public void CreateFamilyMemberIncomeSource(FamilyMemberIncomeSourse familyMemberIncomeSourse) { }
	}
}
