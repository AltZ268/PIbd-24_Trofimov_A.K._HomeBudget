using HomeBudget.Reports;
using HomeBudget.Repositories;
using HomeBudget.Repositories.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace HomeBudget
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();
			var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", optional: false).Build();
			Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
			try
			{
				Log.Information("Приложение запущено");
				Application.Run(CreateContainer().Resolve<FormHomeBudget>());
			}
			catch (Exception ex)
			{
				Log.Fatal(ex, "Приложение аварийно завершено");
				throw;
			}
			finally
			{
				Log.CloseAndFlush();
			}
		}

		private static IUnityContainer CreateContainer()
		{
			var container = new UnityContainer();
			container.RegisterInstance<ILoggerFactory>(LoggerFactory.Create(builder => builder.AddSerilog(Log.Logger, dispose: false)));
			container.RegisterType(typeof(ILogger<>), typeof(Logger<>));
			container.RegisterType<DataContext>(new TransientLifetimeManager());
			container.RegisterType<IBudgetPlanRepository, BudgetPlanRepository>(new TransientLifetimeManager());
			container.RegisterType<IExpencesAndRevenuesRepository, ExpencesAndRevenuesRepository>(new TransientLifetimeManager());
			container.RegisterType<IFamilyMemberRepository, FamilyMemberRepository>(new TransientLifetimeManager());
			container.RegisterType<IIncomeSourceRepository, IncomeSourceRepository>(new TransientLifetimeManager());
			container.RegisterType<IFamilyMemberIncomeSourceRepository, FamilyMemberIncomeSourceRepository>(new TransientLifetimeManager());
            container.RegisterType<ReferenceBookReport>(new TransientLifetimeManager());
            container.RegisterType<OperationsReport>(new TransientLifetimeManager());
            container.RegisterType<ExpensesPieChartReport>(new TransientLifetimeManager());
            return container;
		}
	}
}