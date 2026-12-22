using HomeBudget.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeBudget.Repositories
{
	public interface IFamilyMemberIncomeSourceRepository
	{
		IEnumerable<FamilyMemberIncomeSourse> ReadFamilyMemberIncomeSources();

		void CreateFamilyMemberIncomeSource(FamilyMemberIncomeSourse familyMemberIncomeSourse);
	}
}
