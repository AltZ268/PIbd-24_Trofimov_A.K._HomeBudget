using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace HomeBudget.Reports.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder()
        {
            _document = new Document();
            _document.Styles[StyleNames.Normal]!.Font.Name = "Arial";
            _document.Styles[StyleNames.Normal]!.Font.Size = 11;
            _section = _document.AddSection();
            _section.PageSetup.PageFormat = PageFormat.A4;
        }

        public PdfBuilder AddHeader(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.3);
            return this;
        }

        public PdfBuilder AddPieChart(string title, IReadOnlyList<(string Label, double Value)> data)
        {
            if (data is null || data.Count == 0)
            {
                throw new ArgumentException("Нет данных для диаграммы", nameof(data));
            }
            var chart = _section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(15);
            chart.Height = Unit.FromCentimeter(10);
            chart.Format.Font.Name = "Arial";
            chart.Format.Font.Size = 10;
            chart.HeaderArea.AddParagraph(title);
            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());
            series.HasDataLabel = true;
            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(data.Select(x => x.Label).ToArray());
            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
            chart.RightArea.AddLegend();
            return this;
        }

        public void Save(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Не указан путь к файлу", nameof(filePath));
            }
            var renderer = new PdfDocumentRenderer { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}