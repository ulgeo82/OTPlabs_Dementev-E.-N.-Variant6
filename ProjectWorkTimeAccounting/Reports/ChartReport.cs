using Microsoft.Extensions.Logging;
using ProjectWorkTimeAccounting.Repositories;

namespace ProjectWorkTimeAccounting.Reports;

// Отчет: круговая диаграмма распределения рабочих часов по проектам за дату в PDF
public class ChartReport
{
    private readonly IWorkTimeRecordRepository _workTimeRecordRepository;

    private readonly IProjectRepository _projectRepository;

    private readonly ILogger<ChartReport> _logger;

    public ChartReport(IWorkTimeRecordRepository workTimeRecordRepository, IProjectRepository projectRepository,
        ILogger<ChartReport> logger)
    {
        _workTimeRecordRepository = workTimeRecordRepository ?? throw new ArgumentNullException(nameof(workTimeRecordRepository));
        _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime date)
    {
        _logger.LogInformation("Формирование диаграммы: файл {filePath}, дата {date}", filePath, date);

        try
        {
            var data = GetData(date.Date);
            var builder = new PdfBuilder(filePath)
                .AddHeader("Распределение рабочих часов по проектам")
                .AddParagraph($"Дата: {date:dd.MM.yyyy}");

            if (data.Count == 0)
            {
                builder.AddParagraph("За выбранную дату нет записей учета рабочего времени.");
            }
            else
            {
                builder
                    .AddParagraph($"Всего отработано: {data.Sum(x => x.Value):0.##} ч")
                    .AddPieChart("Часы по проектам", data);
            }

            builder.Build();
            _logger.LogInformation("Диаграмма сформирована: {filePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании диаграммы");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData(DateTime date)
    {
        var projects = _projectRepository.ReadProjects().ToDictionary(x => x.Id, x => x.Name);

        return _workTimeRecordRepository
            .ReadWorkTimeRecords(dateFrom: date, dateTo: date)
            .Where(x => x.WorkDate.Date == date)
            .SelectMany(x => x.WorkTimeRecordProjects)
            .GroupBy(x => x.ProjectId, (projectId, items) => new
            {
                Caption = projects.GetValueOrDefault(projectId, "Без названия"),
                Value = (double)items.Sum(y => y.Hours)
            })
            .OrderByDescending(x => x.Value)
            .Select(x => (x.Caption, x.Value))
            .ToList();
    }
}
