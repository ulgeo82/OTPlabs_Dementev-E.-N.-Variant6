using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ProjectWorkTimeAccounting.Reports;

// Строитель документа Excel (.xlsx)
internal class ExcelBuilder
{
    private readonly string _filePath;

    private readonly SheetData _sheetData;

    private readonly MergeCells _mergeCells;

    private readonly Columns _columns;

    private uint _rowIndex = 0;

    public ExcelBuilder(string filePath)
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
        _sheetData = new SheetData();
        _mergeCells = new MergeCells();
        _columns = new Columns();
        _rowIndex = 1;
    }

    public ExcelBuilder AddHeader(string header, int startIndex, int count)
    {
        CreateCell(startIndex, _rowIndex, header, StyleIndex.BoldTextWithoutBorder);
        for (var i = startIndex + 1; i < startIndex + count; ++i)
        {
            CreateCell(i, _rowIndex, string.Empty, StyleIndex.SimpleTextWithoutBorder);
        }

        _mergeCells.Append(new MergeCell
        {
            Reference = new StringValue($"{GetExcelColumnName(startIndex)}{_rowIndex}:{GetExcelColumnName(startIndex + count - 1)}{_rowIndex}")
        });

        _rowIndex++;
        return this;
    }

    public ExcelBuilder AddParagraph(string text, int columnIndex)
    {
        CreateCell(columnIndex, _rowIndex++, text, StyleIndex.SimpleTextWithoutBorder);
        return this;
    }

    public ExcelBuilder AddTable(int[] columnsWidths, List<string[]> data)
    {
        ArgumentNullException.ThrowIfNull(columnsWidths);
        ArgumentNullException.ThrowIfNull(data);

        if (columnsWidths.Length == 0)
        {
            throw new ArgumentException("Не заданы ширины колонок", nameof(columnsWidths));
        }

        if (data.Count < 2)
        {
            throw new ArgumentException("Таблица должна содержать заголовок и хотя бы одну строку", nameof(data));
        }

        if (data.Any(x => x.Length != columnsWidths.Length))
        {
            throw new InvalidOperationException("Количество колонок в данных не совпадает с количеством ширин");
        }

        uint counter = 1;
        _columns.Append(columnsWidths.Select(x => new Column
        {
            Min = counter,
            Max = counter++,
            Width = x * 1.2,
            CustomWidth = true
        }));

        for (var j = 0; j < data.First().Length; ++j)
        {
            CreateCell(j, _rowIndex, data.First()[j], StyleIndex.BoldTextWithBorder);
        }
        _rowIndex++;

        foreach (var row in data.Skip(1).SkipLast(1))
        {
            for (var j = 0; j < row.Length; ++j)
            {
                CreateCell(j, _rowIndex, row[j], StyleIndex.SimpleTextWithBorder);
            }
            _rowIndex++;
        }

        for (var j = 0; j < data.Last().Length; ++j)
        {
            CreateCell(j, _rowIndex, data.Last()[j], StyleIndex.BoldTextWithBorder);
        }
        _rowIndex++;

        return this;
    }

    public void Build()
    {
        using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
        var workbookPart = spreadsheetDocument.AddWorkbookPart();
        GenerateStyle(workbookPart);
        var workbook = new Workbook();
        workbookPart.Workbook = workbook;

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        worksheetPart.Worksheet = new Worksheet();
        if (_columns.HasChildren)
        {
            worksheetPart.Worksheet.Append(_columns);
        }
        worksheetPart.Worksheet.Append(_sheetData);

        var sheets = workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Лист 1"
        });

        if (_mergeCells.HasChildren)
        {
            worksheetPart.Worksheet.InsertAfter(_mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());
        }
    }

    private static void GenerateStyle(WorkbookPart workbookPart)
    {
        var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        workbookStylesPart.Stylesheet = new Stylesheet();

        var fonts = new Fonts { Count = 2, KnownFonts = BooleanValue.FromBoolean(true) };
        fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font
        {
            FontSize = new FontSize { Val = 11 },
            FontName = new FontName { Val = "Calibri" },
            FontFamilyNumbering = new FontFamilyNumbering { Val = 2 },
            FontScheme = new FontScheme { Val = new EnumValue<FontSchemeValues>(FontSchemeValues.Minor) }
        });
        fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font
        {
            Bold = new Bold(),
            FontSize = new FontSize { Val = 11 },
            FontName = new FontName { Val = "Calibri" },
            FontFamilyNumbering = new FontFamilyNumbering { Val = 2 },
            FontScheme = new FontScheme { Val = new EnumValue<FontSchemeValues>(FontSchemeValues.Minor) }
        });
        workbookStylesPart.Stylesheet.Append(fonts);

        var fills = new Fills { Count = 1 };
        fills.Append(new Fill { PatternFill = new PatternFill { PatternType = new EnumValue<PatternValues>(PatternValues.None) } });
        workbookStylesPart.Stylesheet.Append(fills);

        var borders = new Borders { Count = 2 };
        borders.Append(new Border
        {
            LeftBorder = new LeftBorder(),
            RightBorder = new RightBorder(),
            TopBorder = new TopBorder(),
            BottomBorder = new BottomBorder(),
            DiagonalBorder = new DiagonalBorder()
        });
        borders.Append(new Border
        {
            LeftBorder = new LeftBorder { Style = BorderStyleValues.Thin },
            RightBorder = new RightBorder { Style = BorderStyleValues.Thin },
            TopBorder = new TopBorder { Style = BorderStyleValues.Thin },
            BottomBorder = new BottomBorder { Style = BorderStyleValues.Thin }
        });
        workbookStylesPart.Stylesheet.Append(borders);

        var cellFormats = new CellFormats { Count = 4 };
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0, FormatId = 0, FontId = 0, BorderId = 0, FillId = 0,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true }
        });
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0, FormatId = 0, FontId = 0, BorderId = 1, FillId = 0, ApplyBorder = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true }
        });
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0, FormatId = 0, FontId = 1, BorderId = 0, FillId = 0, ApplyFont = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
        });
        cellFormats.Append(new CellFormat
        {
            NumberFormatId = 0, FormatId = 0, FontId = 1, BorderId = 1, FillId = 0, ApplyFont = true, ApplyBorder = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
        });
        workbookStylesPart.Stylesheet.Append(cellFormats);
    }

    private enum StyleIndex
    {
        SimpleTextWithoutBorder = 0,

        SimpleTextWithBorder = 1,

        BoldTextWithoutBorder = 2,

        BoldTextWithBorder = 3
    }

    private void CreateCell(int columnIndex, uint rowIndex, string text, StyleIndex styleIndex)
    {
        var columnName = GetExcelColumnName(columnIndex);
        var cellReference = columnName + rowIndex;

        var row = _sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex! == rowIndex);
        if (row == null)
        {
            row = new Row { RowIndex = rowIndex };
            _sheetData.Append(row);
        }

        var newCell = row.Elements<Cell>().FirstOrDefault(c => c.CellReference != null && c.CellReference.Value == cellReference);
        if (newCell == null)
        {
            var refCell = row.Elements<Cell>()
                .FirstOrDefault(c => c.CellReference?.Value != null && c.CellReference.Value.Length == cellReference.Length
                    && string.Compare(c.CellReference.Value, cellReference, StringComparison.Ordinal) > 0);

            newCell = new Cell { CellReference = cellReference };
            row.InsertBefore(newCell, refCell);
        }

        newCell.CellValue = new CellValue(text);
        newCell.DataType = CellValues.String;
        newCell.StyleIndex = (uint)styleIndex;
    }

    private static string GetExcelColumnName(int columnNumber)
    {
        columnNumber += 1;
        var columnName = string.Empty;
        while (columnNumber > 0)
        {
            var modulo = (columnNumber - 1) % 26;
            columnName = Convert.ToChar('A' + modulo) + columnName;
            columnNumber = (columnNumber - modulo) / 26;
        }
        return columnName;
    }
}
