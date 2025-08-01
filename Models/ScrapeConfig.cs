namespace WebScraper.Models
{
    public class ScrapeConfig
    {
        public string Url { get; set; }
        public string Name { get; set; }
        public Dictionary<string, string> Selectors { get; set; }
    }
}