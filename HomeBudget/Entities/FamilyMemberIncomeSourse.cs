using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeBudget.Entities
{
    public class FamilyMemberIncomeSourse
    {
		[Key]
		public int Id { get; private set; }

        public int IncomeSourseId { get; private set; }

		[ForeignKey(nameof(IncomeSourseId))]
		public IncomeSource? IncomeSource { get; private set; }

		public int FamilyMemberId { get; private set; }

		[ForeignKey(nameof(FamilyMemberId))]
		public FamilyMember? FamilyMember { get; private set; }

		public static FamilyMemberIncomeSourse CreateElement(int id, int incomeSourceId, int familyMemberId = 0)
		{
			return new FamilyMemberIncomeSourse { Id = id, IncomeSourseId = incomeSourceId, FamilyMemberId = familyMemberId };
		}
	}
}
