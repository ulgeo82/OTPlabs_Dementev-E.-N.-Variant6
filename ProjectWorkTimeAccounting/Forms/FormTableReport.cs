using ProjectWorkTimeAccounting.Entities;
using ProjectWorkTimeAccounting.Reports;
using ProjectWorkTimeAccounting.Repositories;

namespace ProjectWorkTimeAccounting.Forms;

// Настройка и формирование отчета по специалисту за период в Excel
public partial class FormTableReport : Form
{
    private readonly TableReport _tableReport;

    public FormTableReport(TableReport tableReport, IEmployeeRepository employeeRepository)
    {
        InitializeComponent();
        _tableReport = tableReport ?? throw new ArgumentNullException(nameof(tableReport));
        ArgumentNullException.ThrowIfNull(employeeRepository);

        comboBoxEmployee.DataSource = employeeRepository.ReadEmployees().ToList();
        comboBoxEmployee.DisplayMember = nameof(Employee.FullName);
        comboBoxEmployee.ValueMember = nameof(Employee.Id);

        dateTimePickerDateBegin.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    }

    private void ButtonSelectFilePath_Click(object? sender, EventArgs e)
    {
        using var saveFileDialog = new SaveFileDialog { Filter = "Книга Excel (*.xlsx)|*.xlsx", FileName = "Отчет по специалисту.xlsx" };
        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            textBoxFilePath.Text = saveFileDialog.FileName;
        }
    }

    private void ButtonBuild_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                throw new Exception("Не выбран путь к файлу");
            }

            if (comboBoxEmployee.SelectedIndex < 0)
            {
                throw new Exception("Не выбран специалист");
            }

            if (dateTimePickerDateEnd.Value.Date < dateTimePickerDateBegin.Value.Date)
            {
                throw new Exception("Дата начала должна быть не позже даты окончания");
            }

            if (_tableReport.CreateTable(textBoxFilePath.Text, (int)comboBoxEmployee.SelectedValue!,
                dateTimePickerDateBegin.Value, dateTimePickerDateEnd.Value))
            {
                MessageBox.Show("Документ сформирован", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Возникли ошибки при формировании документа. Подробности в логах", "Формирование документа",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
