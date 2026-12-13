using ProjectWorkTimeAccounting.Reports;

namespace ProjectWorkTimeAccounting.Forms;

// Настройка и формирование диаграммы часов по проектам в PDF
public partial class FormChartReport : Form
{
    private readonly ChartReport _chartReport;

    public FormChartReport(ChartReport chartReport)
    {
        InitializeComponent();
        _chartReport = chartReport ?? throw new ArgumentNullException(nameof(chartReport));
    }

    private void ButtonSelectFilePath_Click(object? sender, EventArgs e)
    {
        using var saveFileDialog = new SaveFileDialog { Filter = "Документ PDF (*.pdf)|*.pdf", FileName = "Диаграмма.pdf" };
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

            if (_chartReport.CreateChart(textBoxFilePath.Text, dateTimePickerDate.Value))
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
