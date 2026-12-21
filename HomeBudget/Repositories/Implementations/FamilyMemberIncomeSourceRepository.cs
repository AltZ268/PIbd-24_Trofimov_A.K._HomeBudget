using HomeBudget.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Repositories.Implementations
{
	public class FamilyMemberIncomeSourceRepository : IFamilyMemberIncomeSourceRepository
	{
		private readonly DataContext _context;

        private readonly ILogger<FamilyMemberIncomeSourceRepository> _logger;

        public FamilyMemberIncomeSourceRepository(DataContext context, ILogger<FamilyMemberIncomeSourceRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public IEnumerable<FamilyMemberIncomeSourse> ReadFamilyMemberIncomeSources()
		{
            _logger.LogInformation("Чтение списка связей член семьи - источник дохода");
            var result = _context.FamilyMemberIncomeSourses.AsNoTracking().ToList();
            _logger.LogInformation("Получено связей член семьи - источник дохода: {Count}", result.Count);
            return result;
        }

		public void CreateFamilyMemberIncomeSource(FamilyMemberIncomeSourse familyMemberIncomeSourse)
		{
            _logger.LogInformation("Создание связи член семьи - источник дохода: IncomeSourceId={IncomeSourceId}, FamilyMemberId={FamilyMemberId}", familyMemberIncomeSourse.IncomeSourseId, familyMemberIncomeSourse.FamilyMemberId);
            try
			{
                var entity = FamilyMemberIncomeSourse.CreateElement(0, familyMemberIncomeSourse.IncomeSourseId, familyMemberIncomeSourse.FamilyMemberId);
                _context.FamilyMemberIncomeSourses.Add(entity);
                _context.SaveChanges();
                _logger.LogInformation("Связь член семьи - источник дохода создана: Id={Id}", entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании связи член семьи - источник дохода");
                throw;
            }
        }
	}
}