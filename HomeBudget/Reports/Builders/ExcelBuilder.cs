using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Globalization;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace HomeBudget.Reports.Builders
{
    public class ExcelBuilder : IDisposable
    {
        private const uint StyleTitle = 1;
        private const uint StyleText = 2;
        private const uint StyleTableHeader = 3;
        private const uint StyleCell = 4;
        private const uint StyleNumber = 5;
        private const uint StyleTotal = 6;
        private const uint StyleTotalNumber = 7;

        private readonly SpreadsheetDocument _document;
        private readonly WorkbookPart _workbookPart;
        private readonly WorksheetPart _worksheetPart;
        private readonly SheetData _sheetData = new();

        private double[] _columnWidths = [];
        private int _columnCount;
        private uint _rowIndex = 1;

        public ExcelBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу", nameof(filePath));
            }

            _document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            _workbookPart = _document.AddWorkbookPart();
            _workbookPart.Workbook = new Workbook();

            var stylesPart = _workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            _worksheetPart = _workbookPart.AddNewPart<WorksheetPart>();
            var sheets = _workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = _workbookPart.GetIdOfPart(_worksheetPart),
                SheetId = 1,
                Name = "Отчёт"
            });
        }

        public ExcelBuilder AddHeader(string text)
        {
            AppendRow([CreateCell(1, text, StyleTitle)]);
            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            AppendRow([CreateCell(1, text, StyleText)]);
            return this;
        }

        public ExcelBuilder AddTable(string[] headers, IReadOnlyList<object?[]> rows, double[] columnWidths)
        {
            if (headers is null || headers.Length == 0)
            {
                throw new ArgumentException("Не заданы заголовки колонок", nameof(headers));
            }
            if (columnWidths is null || columnWidths.Length != headers.Length)
            {
                throw new ArgumentException("Число ширин не совпадает с числом колонок", nameof(columnWidths));
            }
            if (rows.Any(r => r.Length != headers.Length))
            {
                throw new ArgumentException("Число ячеек в строке не совпадает с числом колонок", nameof(rows));
            }

            _columnCount = headers.Length;
            if (_columnWidths.Length == 0)
            {
                _columnWidths = columnWidths;
            }

            AppendRow(headers.Select((h, i) => CreateCell(i + 1, h, StyleTableHeader)));

            foreach (var row in rows)
            {
                AppendRow(row.Select((value, i) =>
                    CreateCell(i + 1, value, IsNumber(value) ? StyleNumber : StyleCell)));
            }

            return this;
        }

        public ExcelBuilder AddTotalRow(object?[] cells)
        {
            if (cells is null || cells.Length != _columnCount)
            {
                throw new ArgumentException("Число ячеек итоговой строки не совпадает с числом колонок", nameof(cells));
            }

            AppendRow(cells.Select((value, i) =>
                CreateCell(i + 1, value, IsNumber(value) ? StyleTotalNumber : StyleTotal)));
            return this;
        }

        public void Save()
        {
            var worksheet = new Worksheet();
            if (_columnWidths.Length > 0)
            {
                worksheet.Append(new Columns(_columnWidths.Select((w, i) => new Column
                {
                    Min = (uint)(i + 1),
                    Max = (uint)(i + 1),
                    Width = w,
                    CustomWidth = true
                })));
            }
            worksheet.Append(_sheetData);

            _worksheetPart.Worksheet = worksheet;
            _worksheetPart.Worksheet.Save();
            _workbookPart.Workbook!.Save();
            _document.Dispose();
        }

        public void Dispose() => _document.Dispose();

        private void AppendRow(IEnumerable<Cell> cells)
        {
            _sheetData.AppendChild(new Row(cells.ToList()) { RowIndex = _rowIndex });
            _rowIndex++;
        }

        private static bool IsNumber(object? value) =>
            value is int or long or double or decimal or float;

        private Cell CreateCell(int column, object? value, uint style)
        {
            var reference = $"{GetColumnName(column)}{_rowIndex}";

            if (value is null)
            {
                return new Cell { CellReference = reference, StyleIndex = style };
            }

            if (IsNumber(value))
            {
                return new Cell
                {
                    CellReference = reference,
                    StyleIndex = style,
                    DataType = CellValues.Number,
                    CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture)!)
                };
            }

            return new Cell
            {
                CellReference = reference,
                StyleIndex = style,
                DataType = CellValues.InlineString,
                InlineString = new InlineString(new Text(value.ToString() ?? string.Empty))
            };
        }

        private static string GetColumnName(int index)
        {
            var name = string.Empty;
            while (index > 0)
            {
                index--;
                name = (char)('A' + index % 26) + name;
                index /= 26;
            }
            return name;
        }

        private static Stylesheet CreateStylesheet()
        {
            var fonts = new Fonts(
                new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" }));

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }));

            var borders = new Borders(
                new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()),
                new Border(
                    new LeftBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder()));

            static CellFormat Format(uint fontId, uint borderId, HorizontalAlignmentValues horizontal) =>
                new(new Alignment
                {
                    Horizontal = horizontal,
                    Vertical = VerticalAlignmentValues.Center,
                    WrapText = true
                })
                {
                    FontId = fontId,
                    FillId = 0,
                    BorderId = borderId,
                    ApplyFont = true,
                    ApplyBorder = borderId != 0,
                    ApplyAlignment = true
                };

            var cellFormats = new CellFormats(
                new CellFormat(),
                Format(2, 0, HorizontalAlignmentValues.Left),
                Format(0, 0, HorizontalAlignmentValues.Left),
                Format(1, 1, HorizontalAlignmentValues.Center),
                Format(0, 1, HorizontalAlignmentValues.Left),
                Format(0, 1, HorizontalAlignmentValues.Right),
                Format(1, 1, HorizontalAlignmentValues.Left),
                Format(1, 1, HorizontalAlignmentValues.Right));

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }
    }
}