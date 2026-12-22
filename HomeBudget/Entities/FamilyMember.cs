using HomeBudget.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeBudget.Entities
{
    public class FamilyMember
    {
		[Key]
		public int Id { get; private set; }

		[Required, MaxLength(100)]
		public string Name { get; private set; } = string.Empty;

		public List<FamilyMemberIncomeSourse> FamilyMemberIncomeSourses { get; private set; } = [];

		public Preferences Preferences { get; private set; }

        public static FamilyMember CreateEntity(int id, string name, IEnumerable<FamilyMemberIncomeSourse> familyMemberIncomeSourses, Preferences preferences)
        {
            return new FamilyMember
            {
                Id = id,
                Name = name,
                FamilyMemberIncomeSourses = familyMemberIncomeSourses.ToList(),
                Preferences = preferences
            };
        }
    }
}
