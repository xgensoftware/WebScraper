using HtmlAgilityPack;
using ClosedXML.Excel;
using WebScraper.Models;

namespace WebScraper.Services
{
    public class ScraperService
    {
        public async Task ScrapeAndExportAsync(List<ScrapeConfig> configs, string outputPath)
        {
            using var workbook = new XLWorkbook();

            foreach (var config in configs)
            {
                var worksheet = workbook.Worksheets.Add(config.Name ?? "Sheet");
                var html = await LoadHtmlAsync(config.Url);
                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                var rows = new List<Dictionary<string, string>>();

                var baseNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'church-entry')]");
                if (baseNodes == null) continue;

                foreach (var node in baseNodes)
                {
                    var row = new Dictionary<string, string>();
                    foreach (var kvp in config.Selectors)
                    {
                        var selected = node.SelectSingleNode(kvp.Value);
                        row[kvp.Key] = selected?.InnerText.Trim() ?? "";
                    }
                    rows.Add(row);
                }

                int col = 1;
                foreach (var key in config.Selectors.Keys)
                {
                    worksheet.Cell(1, col).Value = key;
                    col++;
                }

                for (int i = 0; i < rows.Count; i++)
                {
                    int dataCol = 1;
                    foreach (var key in config.Selectors.Keys)
                    {
                        worksheet.Cell(i + 2, dataCol).Value = rows[i][key];
                        dataCol++;
                    }
                }

                worksheet.Columns().AdjustToContents();
            }

            workbook.SaveAs(outputPath);
        }

        private async Task<string> LoadHtmlAsync(string url)
        {
            using var client = new HttpClient();
            return await client.GetStringAsync(url);
        }
    }
}