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
    public class BudgetPlan
    {
		[Key]
		public int Id { get; private set; }

        public int TotalExpences { get; private set; }

        public int TotalRevenue { get; private set; }

		[Column(TypeName = "timestamp without time zone")]
		public DateTime StartingDate { get; private set; }

		[Column(TypeName = "timestamp without time zone")]
		public DateTime EndingDate { get; private set; }

        public BudgetStatus Status { get; private set; }

        public static BudgetPlan CreateOperation(int id, int totalExpences, int totalRevenue, DateTime startingDate, DateTime endingDate, BudgetStatus status = BudgetStatus.WorkInProgress)
        {
            return new BudgetPlan
            {
                Id = id,
                TotalExpences = totalExpences,
                TotalRevenue = totalRevenue,
                StartingDate = startingDate,
                EndingDate = endingDate,
                Status = status
            };
        }
    }
}
