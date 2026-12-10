using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace ProjectWorkTimeAccounting.Reports;

// Строитель документа PDF с поддержкой кириллицы и диаграмм
internal class PdfBuilder
{
    private readonly string _filePath;

    private readonly Document _document;

    public PdfBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        PdfFontResolver.Register();

        _filePath = filePath;
        _document = new Document();
        DefineStyles();
    }

    public PdfBuilder AddHeader(string header)
    {
        _document.AddSection().AddParagraph(header, "NormalBold");
        return this;
    }

    public PdfBuilder AddParagraph(string text)
    {
        _document.LastSection.AddParagraph(text, "Normal");
        return this;
    }

    public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentNullException(nameof(title));
        }

        if (data == null || data.Count == 0)
        {
            throw new ArgumentException("Нет данных для диаграммы", nameof(data));
        }

        var chart = new Chart(ChartType.Pie2D);
        var series = chart.SeriesCollection.AddSeries();
        series.Add(data.Select(x => x.Value).ToArray());

        var xSeries = chart.XValues.AddXSeries();
        xSeries.Add(data.Select(x => x.Caption).ToArray());

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(12);

        chart.TopArea.AddParagraph(title);

        chart.XAxis.MajorTickMark = TickMarkType.Outside;
        chart.YAxis.MajorTickMark = TickMarkType.Outside;
        chart.YAxis.HasMajorGridlines = true;

        chart.PlotArea.LineFormat.Width = 1;
        chart.PlotArea.LineFormat.Visible = true;

        chart.TopArea.AddLegend();

        _document.LastSection.Add(chart);
        return this;
    }

    public void Build()
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(_filePath);
    }

    private void DefineStyles()
    {
        var normalStyle = _document.Styles["Normal"]!;
        normalStyle.Font.Name = PdfFontResolver.FamilyName;
        normalStyle.Font.Size = 12;

        var headerStyle = _document.Styles.AddStyle("NormalBold", "Normal");
        headerStyle.Font.Bold = true;
        headerStyle.Font.Size = 16;
        headerStyle.ParagraphFormat.SpaceAfter = Unit.FromPoint(10);
    }
}

// Подключение шрифта Arial из Windows для вывода кириллицы в PDF
internal class PdfFontResolver : IFontResolver
{
    public const string FamilyName = "Arial";

    private static readonly object Lock = new();

    private static readonly string[] FontFolders =
    [
        Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
        @"C:\Windows\Fonts",
        "/usr/share/fonts/truetype/dejavu"
    ];

    private static readonly Dictionary<string, string[]> FontFiles = new()
    {
        ["regular"] = ["arial.ttf", "DejaVuSans.ttf"],
        ["bold"] = ["arialbd.ttf", "DejaVuSans-Bold.ttf"],
        ["italic"] = ["ariali.ttf", "DejaVuSans-Oblique.ttf"],
        ["bolditalic"] = ["arialbi.ttf", "DejaVuSans-BoldOblique.ttf"]
    };

    public static void Register()
    {
        lock (Lock)
        {
            if (GlobalFontSettings.FontResolver is not PdfFontResolver)
            {
                GlobalFontSettings.FontResolver = new PdfFontResolver();
            }
        }
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        var face = (isBold, isItalic) switch
        {
            (true, true) => "bolditalic",
            (true, false) => "bold",
            (false, true) => "italic",
            _ => "regular"
        };
        return new FontResolverInfo(face);
    }

    public byte[]? GetFont(string faceName)
    {
        var path = FontFiles[faceName]
            .SelectMany(file => FontFolders.Where(folder => !string.IsNullOrEmpty(folder)).Select(folder => Path.Combine(folder, file)))
            .FirstOrDefault(File.Exists);

        return path == null
            ? throw new FileNotFoundException("Не найден шрифт для формирования PDF")
            : File.ReadAllBytes(path);
    }
}
