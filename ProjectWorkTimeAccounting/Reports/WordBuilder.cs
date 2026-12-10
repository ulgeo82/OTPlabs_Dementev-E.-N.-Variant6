using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ProjectWorkTimeAccounting.Reports;

// Строитель документа Word (.docx)
internal class WordBuilder
{
    private readonly string _filePath;

    private readonly Document _document;

    private readonly Body _body;

    public WordBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _filePath = filePath;
        _document = new Document();
        _body = _document.AppendChild(new Body());
    }

    public WordBuilder AddHeader(string header)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.AppendChild(new RunProperties(new Bold(), new FontSize { Val = "32" }));
        run.AppendChild(new Text(header));
        return this;
    }

    public WordBuilder AddParagraph(string text)
    {
        var paragraph = _body.AppendChild(new Paragraph());
        var run = paragraph.AppendChild(new Run());
        run.AppendChild(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
        return this;
    }

    public WordBuilder AddTable(int[] widths, List<string[]> data)
    {
        ArgumentNullException.ThrowIfNull(widths);
        ArgumentNullException.ThrowIfNull(data);

        if (widths.Length == 0)
        {
            throw new ArgumentException("Не заданы ширины колонок", nameof(widths));
        }

        if (data.Count == 0)
        {
            throw new ArgumentException("Нет данных для таблицы", nameof(data));
        }

        if (data.Any(x => x.Length != widths.Length))
        {
            throw new InvalidOperationException("Количество колонок в данных не совпадает с количеством ширин");
        }

        var table = new Table();
        table.AppendChild(new TableProperties(
            new TableBorders(
                new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 })));

        var tableGrid = new TableGrid();
        foreach (var gridColumn in widths.Select(x => new GridColumn { Width = x.ToString() }))
        {
            tableGrid.AppendChild(gridColumn);
        }
        table.AppendChild(tableGrid);

        table.AppendChild(CreateRow(data.First(), widths, true));
        foreach (var row in data.Skip(1).Select(x => CreateRow(x, widths, false)))
        {
            table.AppendChild(row);
        }

        _body.AppendChild(table);
        _body.AppendChild(new Paragraph());
        return this;
    }

    public void Build()
    {
        using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = _document;
    }

    private static TableRow CreateRow(string[] values, int[] widths, bool isBold)
    {
        var tableRow = new TableRow();
        foreach (var cell in values.Select((value, index) => CreateCell(value, widths[index], isBold)))
        {
            tableRow.AppendChild(cell);
        }
        return tableRow;
    }

    private static TableCell CreateCell(string value, int width, bool isBold)
    {
        var run = new Run();
        if (isBold)
        {
            run.AppendChild(new RunProperties(new Bold()));
        }
        run.AppendChild(new Text(value ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });

        return new TableCell(
            new TableCellProperties(new TableCellWidth { Width = width.ToString(), Type = TableWidthUnitValues.Dxa }),
            new Paragraph(run));
    }
}
