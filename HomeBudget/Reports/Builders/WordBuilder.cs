using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace HomeBudget.Reports.Builders
{
    public class WordBuilder : IDisposable
    {
        private readonly WordprocessingDocument _document;
        private readonly MainDocumentPart _mainPart;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу", nameof(filePath));
            }
            _document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            _mainPart = _document.AddMainDocumentPart();
            _mainPart.Document = new Document();
            _body = _mainPart.Document.AppendChild(new Body());
        }

        public WordBuilder AddHeader(string text)
        {
            var run = new Run(new RunProperties(new Bold(), new FontSize { Val = "32" }), CreateText(text));
            _body.AppendChild(new Paragraph(new ParagraphProperties(new SpacingBetweenLines { Before = "240", After = "120" }), run));
            return this;
        }

        public WordBuilder AddParagraph(string text)
        {
            _body.AppendChild(new Paragraph(new Run(CreateText(text))));
            return this;
        }

        public WordBuilder AddTable(int[] columnWidths, IReadOnlyList<string[]> rows)
        {
            if (columnWidths is null || columnWidths.Length == 0)
            {
                throw new ArgumentException("Не заданы ширины колонок", nameof(columnWidths));
            }
            if (rows is null || rows.Count == 0)
            {
                throw new ArgumentException("Нет данных для таблицы", nameof(rows));
            }
            if (rows.Any(r => r.Length != columnWidths.Length))
            {
                throw new ArgumentException("Число ячеек в строке не совпадает с числом колонок");
            }
            var table = new Table(new TableProperties(new TableBorders(new TopBorder { Val = BorderValues.Single, Size = 8 }, new LeftBorder { Val = BorderValues.Single, Size = 8 }, new BottomBorder { Val = BorderValues.Single, Size = 8 }, new RightBorder { Val = BorderValues.Single, Size = 8 }, new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 }, new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }), new TableLayout { Type = TableLayoutValues.Fixed }));
            table.AppendChild(new TableGrid(columnWidths.Select(w => new GridColumn { Width = w.ToString() })));
            table.AppendChild(CreateRow(rows.First(), columnWidths, true));
            foreach (var row in rows.Skip(1))
            {
                table.AppendChild(CreateRow(row, columnWidths, false));
            }
            _body.AppendChild(table);
            _body.AppendChild(new Paragraph());
            return this;
        }

        public void Save()
        {
            _mainPart.Document!.Save();
            _document.Dispose();
        }

        public void Dispose() => _document.Dispose();

        private static Text CreateText(string text) => new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve };

        private static TableRow CreateRow(string[] cells, int[] widths, bool bold)
        {
            return new TableRow(cells.Select((text, i) =>
            {
                var run = new Run(CreateText(text));
                if (bold)
                {
                    run.PrependChild(new RunProperties(new Bold()));
                }
                return new TableCell(
                    new TableCellProperties(new TableCellWidth
                    {
                        Type = TableWidthUnitValues.Dxa,
                        Width = widths[i].ToString()
                    }),
                    new Paragraph(run));
            }));
        }
    }
}