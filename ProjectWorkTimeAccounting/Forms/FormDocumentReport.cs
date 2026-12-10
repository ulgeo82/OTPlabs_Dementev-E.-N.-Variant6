using ProjectWorkTimeAccounting.Reports;

namespace ProjectWorkTimeAccounting.Forms;

// Настройка и формирование отчета по справочникам в Word
public partial class FormDocumentReport : Form
{
    private readonly DocReport _docReport;

    public FormDocumentReport(DocReport docReport)
    {
        InitializeComponent();
        _docReport = docReport ?? throw new ArgumentNullException(nameof(docReport));
    }

    private void ButtonSelectFilePath_Click(object? sender, EventArgs e)
    {
        using var saveFileDialog = new SaveFileDialog { Filter = "Документ Word (*.docx)|*.docx", FileName = "Справочники.docx" };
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

            if (!checkBoxQualifications.Checked && !checkBoxEmployees.Checked && !checkBoxProjects.Checked)
            {
                throw new Exception("Не выбран ни один справочник");
            }

            if (_docReport.CreateDoc(textBoxFilePath.Text, checkBoxQualifications.Checked, checkBoxEmployees.Checked, checkBoxProjects.Checked))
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
