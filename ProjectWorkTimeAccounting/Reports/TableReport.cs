using Microsoft.Extensions.Logging;
using System.Globalization;
using ProjectWorkTimeAccounting.Repositories;

namespace ProjectWorkTimeAccounting.Reports;

// Отчет: учет времени и начисления по специалисту за период в Excel
public class TableReport
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    private static readonly string[] Header = ["Дата", "Операция", "Отработано, ч", "Оплачено, ч", "Начислено, руб."];

    private readonly IWorkTimeRecordRepository _workTimeRecordRepository;

    private readonly ISalaryPaymentRepository _salaryPaymentRepository;

    private readonly IEmployeeRepository _employeeRepository;

    private readonly IProjectRepository _projectRepository;

    private readonly ILogger<TableReport> _logger;

    public TableReport(IWorkTimeRecordRepository workTimeRecordRepository, ISalaryPaymentRepository salaryPaymentRepository,
        IEmployeeRepository employeeRepository, IProjectRepository projectRepository, ILogger<TableReport> logger)
    {
        _workTimeRecordRepository = workTimeRecordRepository ?? throw new ArgumentNullException(nameof(workTimeRecordRepository));
        _salaryPaymentRepository = salaryPaymentRepository ?? throw new ArgumentNullException(nameof(salaryPaymentRepository));
        _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int employeeId, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("Формирование отчета по специалисту: файл {filePath}, специалист {employeeId}, период {start} - {end}",
            filePath, employeeId, startDate, endDate);

        try
        {
            var employee = _employeeRepository.ReadEmployeeById(employeeId);

            new ExcelBuilder(filePath)
                .AddHeader("Учет рабочего времени и начислений", 0, Header.Length)
                .AddParagraph($"Специалист: {employee.FullName}", 0)
                .AddParagraph($"Период: с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                .AddTable([12, 40, 16, 16, 18], GetData(employeeId, startDate.Date, endDate.Date))
                .Build();

            _logger.LogInformation("Отчет по специалисту сформирован: {filePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании отчета по специалисту");
            return false;
        }
    }

    private List<string[]> GetData(int employeeId, DateTime startDate, DateTime endDate)
    {
        var projects = _projectRepository.ReadProjects().ToDictionary(x => x.Id, x => x.Name);

        var workTimeRows = _workTimeRecordRepository
            .ReadWorkTimeRecords(dateFrom: startDate, dateTo: endDate, employeeId: employeeId)
            .Select(x => new ReportRow
            {
                Date = x.WorkDate,
                Operation = "Учет времени: " + string.Join(", ", x.WorkTimeRecordProjects
                    .Select(y => $"{projects.GetValueOrDefault(y.ProjectId, "?")} ({y.Hours:0.##} ч)")),
                HoursWorked = x.WorkTimeRecordProjects.Sum(y => y.Hours)
            });

        var paymentRows = _salaryPaymentRepository
            .ReadSalaryPayments(dateFrom: startDate, dateTo: endDate, employeeId: employeeId)
            .Select(x => new ReportRow
            {
                Date = x.PaymentMonth,
                Operation = $"Начисление зарплаты за {x.PaymentMonth:MM.yyyy}",
                HoursPaid = x.HoursWorked,
                Amount = x.Amount
            });

        var rows = workTimeRows
            .Union(paymentRows)
            .Where(x => x.Date >= startDate && x.Date <= endDate)
            .OrderBy(x => x.Date)
            .ToList();

        return new List<string[]> { Header }
            .Union(rows.Select(x => new[]
            {
                x.Date.ToString("dd.MM.yyyy"),
                x.Operation,
                x.HoursWorked?.ToString("0.##", Russian) ?? string.Empty,
                x.HoursPaid?.ToString("0.##", Russian) ?? string.Empty,
                x.Amount?.ToString("N2", Russian) ?? string.Empty
            }))
            .Union([
            [
                "Итого",
                $"Операций: {rows.Count}",
                rows.Sum(x => x.HoursWorked ?? 0).ToString("0.##", Russian),
                rows.Sum(x => x.HoursPaid ?? 0).ToString("0.##", Russian),
                rows.Sum(x => x.Amount ?? 0).ToString("N2", Russian)
            ]])
            .ToList();
    }

    private class ReportRow
    {
        public DateTime Date { get; init; }

        public string Operation { get; init; } = string.Empty;

        public decimal? HoursWorked { get; init; }

        public decimal? HoursPaid { get; init; }

        public decimal? Amount { get; init; }
    }
}
