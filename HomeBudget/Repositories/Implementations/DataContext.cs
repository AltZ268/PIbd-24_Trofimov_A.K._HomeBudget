using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeBudget.Repositories.Implementations
{
	public class DataContext : DbContext
	{
		public DbSet<BudgetPlan> BudgetPlans => Set<BudgetPlan>();
		public DbSet<ExpencesAndRevenues> ExpencesAndRevenues => Set<ExpencesAndRevenues>();
		public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();
		public DbSet<IncomeSource> IncomeSources => Set<IncomeSource>();
		public DbSet<FamilyMemberIncomeSourse> FamilyMemberIncomeSourses => Set<FamilyMemberIncomeSourse>();

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			var config = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", optional: false).Build();
			optionsBuilder.UseNpgsql(config.GetConnectionString("DefaultConnection"));
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<ExpencesAndRevenues>(e =>
			{
				e.HasOne<FamilyMember>().WithMany().HasForeignKey(x => x.FamilyMemberId).OnDelete(DeleteBehavior.Restrict);
				e.HasOne<BudgetPlan>().WithMany().HasForeignKey(x => x.BudgetPlanId).OnDelete(DeleteBehavior.Cascade);
			});
			modelBuilder.Entity<FamilyMemberIncomeSourse>(e =>
			{
				e.HasOne(x => x.FamilyMember).WithMany(x => x.FamilyMemberIncomeSourses).HasForeignKey(x => x.FamilyMemberId).OnDelete(DeleteBehavior.Cascade);
				e.HasOne(x => x.IncomeSource).WithMany().HasForeignKey(x => x.IncomeSourseId).OnDelete(DeleteBehavior.Restrict);
			});
		}
	}
}
