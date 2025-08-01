using WebScraper.Models;
using WebScraper.Services;

class Program
{
    static async Task Main(string[] args)
    {
        var configs = new List<ScrapeConfig>
        {
            new ScrapeConfig
            {
                Name = "Churches",
                Url = "https://www.rcdea.org.uk/churches/",
                Selectors = new Dictionary<string, string>
                {
                    { "Name", ".//h2" },
                    { "Address", ".//div[@class='church-address']" },
                    { "Contact", ".//div[@class='church-contact']" }
                }
            }
        };

        var scraper = new ScraperService();
        await scraper.ScrapeAndExportAsync(configs, "Churches.xlsx");

        Console.WriteLine("Scraping completed.");
    }
}