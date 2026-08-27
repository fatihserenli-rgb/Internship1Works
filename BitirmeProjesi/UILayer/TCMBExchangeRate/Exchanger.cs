using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TcmbKurUygulamasi
{
    public class CurrencyRate
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal ForexBuying { get; set; }
        public decimal ForexSelling { get; set; }
        public decimal? BanknoteBuying { get; set; }
        public decimal? BanknoteSelling { get; set; }
    }

    public class TcmbKurService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string TcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";

        public async Task<(CurrencyRate? Usd, CurrencyRate? Eur)> GetUsdAndEurRatesAsync()
        {
            try
            {
                var xmlString = await _httpClient.GetStringAsync(TcmbUrl);
                var xdoc = XDocument.Parse(xmlString);
                var usd = ParseCurrency(xdoc, "USD");
                var eur = ParseCurrency(xdoc, "EUR");

                return (usd, eur);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kur çekilirken hata oluştu: {ex.Message}");
                return (null, null);
            }
        }

        private CurrencyRate? ParseCurrency(XDocument doc, string currencyCode)
        {
            var element = doc.Root?.Elements("Currency")
                .FirstOrDefault(e => e.Attribute("CurrencyCode")?.Value == currencyCode);

            if (element == null) return null;

            var culture = CultureInfo.InvariantCulture;

            return new CurrencyRate
            {
                Code = currencyCode,
                Name = element.Element("Isim")?.Value ?? string.Empty,
                ForexBuying = decimal.TryParse(element.Element("ForexBuying")?.Value, NumberStyles.Any, culture, out var fb) ? fb : 0,
                ForexSelling = decimal.TryParse(element.Element("ForexSelling")?.Value, NumberStyles.Any, culture, out var fs) ? fs : 0,
                BanknoteBuying = decimal.TryParse(element.Element("BanknoteBuying")?.Value, NumberStyles.Any, culture, out var bb) ? bb : null,
                BanknoteSelling = decimal.TryParse(element.Element("BanknoteSelling")?.Value, NumberStyles.Any, culture, out var bs) ? bs : null
            };
        }
    }
}
