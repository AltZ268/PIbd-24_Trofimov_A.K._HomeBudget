using HomeBudget.Reports.Builders;
using HomeBudget.Repositories;
using Microsoft.Extensions.Logging;

namespace HomeBudget.Reports
{
    public class ReferenceBookReport
    {
        private readonly IFamilyMemberRepository _familyMemberRepository;
        private readonly IIncomeSourceRepository _incomeSourceRepository;
        private readonly ILogger<ReferenceBookReport> _logger;

        public ReferenceBookReport(
            IFamilyMemberRepository familyMemberRepository,
            IIncomeSourceRepository incomeSourceRepository,
            ILogger<ReferenceBookReport> logger)
        {
            _familyMemberRepository = familyMemberRepository ?? throw new ArgumentNullException(nameof(familyMemberRepository));
            _incomeSourceRepository = incomeSourceRepository ?? throw new ArgumentNullException(nameof(incomeSourceRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Create(string filePath, bool includeFamilyMembers, bool includeIncomeSources)
        {
            _logger.LogInformation("Формирование отчёта по справочникам: файл={FilePath}, члены семьи={FamilyMembers}, источники дохода={IncomeSources}", filePath, includeFamilyMembers, includeIncomeSources);
            try
            {
                if (!includeFamilyMembers && !includeIncomeSources)
                {
                    throw new InvalidOperationException("Не выбрано ни одного справочника");
                }
                using var builder = new WordBuilder(filePath);
                builder.AddHeader("Справочники домашнего бюджета");
                if (includeFamilyMembers)
                {
                    AddFamilyMembers(builder);
                }
                if (includeIncomeSources)
                {
                    AddIncomeSources(builder);
                }
                builder.Save();
                _logger.LogInformation("Отчёт по справочникам сформирован: {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчёта по справочникам: {FilePath}", filePath);
                throw;
            }
        }

        private void AddFamilyMembers(WordBuilder builder)
        {
            var sourceNames = _incomeSourceRepository.ReadIncomeSources()
                .ToDictionary(x => x.Id, x => x.Type);

            var rows = new List<string[]> { new[] { "Id", "Имя", "Предпочтения", "Источники дохода" } };
            rows.AddRange(_familyMemberRepository.ReadFamilyMembers()
                .OrderBy(x => x.Name)
                .Select(x => new[]
                {
                    x.Id.ToString(),
                    x.Name,
                    x.Preferences.ToString(),
                    string.Join(", ", x.FamilyMemberIncomeSourses
                        .Where(s => sourceNames.ContainsKey(s.IncomeSourseId))
                        .Select(s => sourceNames[s.IncomeSourseId]))
                }));

            builder.AddHeader("Члены семьи");
            builder.AddTable(new[] { 700, 2200, 3000, 3100 }, rows);
        }

        private void AddIncomeSources(WordBuilder builder)
        {
            var rows = new List<string[]> { new[] { "Id", "Тип источника дохода" } };
            rows.AddRange(_incomeSourceRepository.ReadIncomeSources()
                .OrderBy(x => x.Type)
                .Select(x => new[] { x.Id.ToString(), x.Type }));

            builder.AddHeader("Источники дохода");
            builder.AddTable(new[] { 800, 8200 }, rows);
        }
    }
}