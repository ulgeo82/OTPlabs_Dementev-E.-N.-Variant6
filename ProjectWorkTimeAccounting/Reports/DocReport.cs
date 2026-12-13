using Microsoft.Extensions.Logging;
using System.Globalization;
using ProjectWorkTimeAccounting.Repositories;

namespace ProjectWorkTimeAccounting.Reports;

// Отчет: выгрузка справочников в Word
public class DocReport
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IQualificationRepository _qualificationRepository;

    private readonly IEmployeeRepository _employeeRepository;

    private readonly IProjectRepository _projectRepository;

    private readonly ILogger<DocReport> _logger;

    public DocReport(IQualificationRepository qualificationRepository, IEmployeeRepository employeeRepository,
        IProjectRepository projectRepository, ILogger<DocReport> logger)
    {
        _qualificationRepository = qualificationRepository ?? throw new ArgumentNullException(nameof(qualificationRepository));
        _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateDoc(string filePath, bool includeQualifications, bool includeEmployees, bool includeProjects)
    {
        _logger.LogInformation("Формирование отчета по справочникам: файл {filePath}, квалификации {q}, специалисты {e}, проекты {p}",
            filePath, includeQualifications, includeEmployees, includeProjects);

        try
        {
            var builder = new WordBuilder(filePath)
                .AddHeader("Справочники учета рабочего времени")
                .AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (includeQualifications)
            {
                builder.AddHeader("Квалификации").AddTable([3500, 2500], GetQualifications());
            }

            if (includeEmployees)
            {
                builder.AddHeader("Специалисты").AddTable([3500, 2000, 2500], GetEmployees());
            }

            if (includeProjects)
            {
                builder.AddHeader("Проекты").AddTable([2400, 1900, 1900, 1900, 1400], GetProjects());
            }

            builder.Build();
            _logger.LogInformation("Отчет по справочникам сформирован: {filePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании отчета по справочникам");
            return false;
        }
    }

    private List<string[]> GetQualifications()
    {
        return new List<string[]> { new[] { "Название", "Почасовая ставка, руб." } }
            .Union(_qualificationRepository.ReadQualifications()
                .Select(x => new[] { x.Name, x.HourlyRate.ToString("N2", Russian) }))
            .ToList();
    }

    private List<string[]> GetEmployees()
    {
        var qualifications = _qualificationRepository.ReadQualifications().ToDictionary(x => x.Id, x => x.Name);

        return new List<string[]> { new[] { "ФИО", "Должность", "Квалификация" } }
            .Union(_employeeRepository.ReadEmployees()
                .Select(x => new[]
                {
                    x.FullName,
                    EnumNames.GetName(x.EmployeePost),
                    qualifications.GetValueOrDefault(x.QualificationId, string.Empty)
                }))
            .ToList();
    }

    private List<string[]> GetProjects()
    {
        var employees = _employeeRepository.ReadEmployees().ToDictionary(x => x.Id, x => x.FullName);

        return new List<string[]> { new[] { "Название", "Тип", "Менеджер", "Разработчик", "Дата начала" } }
            .Union(_projectRepository.ReadProjects()
                .Select(x => new[]
                {
                    x.Name,
                    EnumNames.GetName(x.ProjectType),
                    employees.GetValueOrDefault(x.ManagerId, string.Empty),
                    employees.GetValueOrDefault(x.DeveloperId, string.Empty),
                    x.StartDate.ToString("dd.MM.yyyy")
                }))
            .ToList();
    }
}
