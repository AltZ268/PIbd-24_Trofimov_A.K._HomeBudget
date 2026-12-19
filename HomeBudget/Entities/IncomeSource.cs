using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeBudget.Entities
{
    public class IncomeSource
    {
		[Key]
		public int Id { get; private set; }

		[Required, MaxLength(100)]
		public string Type { get; private set; } = string.Empty;

        public static IncomeSource CreateEntity(int id, string type)
        {
            return new IncomeSource { Id = id, Type = type ?? string.Empty };
        }
    }
}
