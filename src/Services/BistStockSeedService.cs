using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public static class BistStockSeedService
    {
        private static readonly StockSeed[] Stocks =
        {
            new("AEFES", "Anadolu Efes", "gida", "Gıda", true),
            new("AGHOL", "Anadolu Grubu Holding", "holding", "Holding", false),
            new("AGROT", "Agrotech", "teknoloji", "Teknoloji", false),
            new("AHGAZ", "Ahlatcı Doğal Gaz", "enerji", "Enerji", false),
            new("AKBNK", "Akbank", "bankacilik", "Bankacılık", true),
            new("AKSA", "Aksa", "enerji", "Enerji", false),
            new("AKSEN", "Aksa Enerji", "enerji", "Enerji", false),
            new("ALARK", "Alarko Holding", "holding", "Holding", false),
            new("ALFAS", "Alfa Solar Enerji", "enerji", "Enerji", false),
            new("ALTNY", "Altınay Savunma", "sanayi", "Sanayi", false),
            new("ANHYT", "Anadolu Hayat Emeklilik", "holding", "Holding", false),
            new("ANSGR", "Anadolu Sigorta", "holding", "Holding", false),
            new("ARCLK", "Arçelik", "sanayi", "Sanayi", false),
            new("ARDYZ", "Ard Yazılım", "teknoloji", "Teknoloji", false),
            new("ASELS", "Aselsan", "teknoloji", "Teknoloji", true),
            new("ASTOR", "Astor Enerji", "teknoloji", "Teknoloji", true),
            new("AVPGY", "Avrupakent GYO", "gayrimenkul", "Gayrimenkul", false),
            new("BIMAS", "BİM Mağazalar", "perakende", "Perakende", true),
            new("BRSAN", "Borusan Mannesmann", "sanayi", "Sanayi", false),
            new("BRYAT", "Borusan Yatırım", "holding", "Holding", false),
            new("BSOKE", "Batısöke Çimento", "cimento", "Çimento", false),
            new("BTCIM", "Batıçim", "cimento", "Çimento", false),
            new("CANTE", "Çan2 Termik", "enerji", "Enerji", false),
            new("CCOLA", "Coca-Cola İçecek", "gida", "Gıda", false),
            new("CIMSA", "Çimsa", "cimento", "Çimento", true),
            new("CLEBI", "Çelebi", "havacilik", "Havacılık", false),
            new("CWENE", "CW Enerji", "enerji", "Enerji", false),
            new("DOAS", "Doğuş Otomotiv", "otomotiv", "Otomotiv", false),
            new("DOHOL", "Doğan Holding", "holding", "Holding", false),
            new("ECILC", "Eczacıbaşı İlaç", "saglik", "Sağlık", false),
            new("EFOR", "Efor Çay", "gida", "Gıda", false),
            new("EGEEN", "Ege Endüstri", "otomotiv", "Otomotiv", false),
            new("EKGYO", "Emlak Konut GYO", "gayrimenkul", "Gayrimenkul", true),
            new("ENERY", "Enerya Enerji", "enerji", "Enerji", false),
            new("ENJSA", "Enerjisa", "enerji", "Enerji", false),
            new("ENKAI", "Enka İnşaat", "enerji", "Enerji", true),
            new("EREGL", "Ereğli Demir Çelik", "sanayi", "Sanayi", true),
            new("EUPWR", "Europower Enerji", "enerji", "Enerji", false),
            new("FROTO", "Ford Otosan", "otomotiv", "Otomotiv", true),
            new("GARAN", "Garanti BBVA", "bankacilik", "Bankacılık", true),
            new("GESAN", "Girişim Elektrik", "enerji", "Enerji", false),
            new("GOLTS", "Göltaş Çimento", "cimento", "Çimento", false),
            new("GRTHO", "Graıntürk Holding", "holding", "Holding", false),
            new("GSRAY", "Galatasaray Sportif", "spor", "Spor", false),
            new("GUBRF", "Gübre Fabrikaları", "sanayi", "Sanayi", false),
            new("HALKB", "Halkbank", "bankacilik", "Bankacılık", false),
            new("HEKTS", "Hektaş", "sanayi", "Sanayi", true),
            new("ISCTR", "İş Bankası C", "bankacilik", "Bankacılık", true),
            new("ISMEN", "İş Yatırım", "holding", "Holding", false),
            new("KARSN", "Karsan", "otomotiv", "Otomotiv", false),
            new("KCAER", "Kocaer Çelik", "sanayi", "Sanayi", false),
            new("KCHOL", "Koç Holding", "holding", "Holding", true),
            new("KONTR", "Kontrolmatik", "teknoloji", "Teknoloji", false),
            new("KONYA", "Konya Çimento", "cimento", "Çimento", false),
            new("KRDMD", "Kardemir D", "sanayi", "Sanayi", true),
            new("KTLEV", "Katılımevim", "gayrimenkul", "Gayrimenkul", false),
            new("LMKDC", "Limak Doğu Anadolu Çimento", "cimento", "Çimento", false),
            new("MAGEN", "Margün Enerji", "enerji", "Enerji", false),
            new("MAVI", "Mavi Giyim", "perakende", "Perakende", false),
            new("MGROS", "Migros", "perakende", "Perakende", true),
            new("MIATK", "Mia Teknoloji", "teknoloji", "Teknoloji", false),
            new("MPARK", "Mlp Sağlık", "saglik", "Sağlık", false),
            new("OBAMS", "Oba Makarnacılık", "gida", "Gıda", false),
            new("ODAS", "Odaş Elektrik", "enerji", "Enerji", false),
            new("OTKAR", "Otokar", "otomotiv", "Otomotiv", false),
            new("OYAKC", "Oyak Çimento", "cimento", "Çimento", false),
            new("PAHOL", "Pasifik Holding", "holding", "Holding", false),
            new("PASEU", "Pasifik Eurasia Lojistik", "gayrimenkul", "Gayrimenkul", false),
            new("PETKM", "Petkim", "sanayi", "Sanayi", true),
            new("PGSUS", "Pegasus", "havacilik", "Havacılık", true),
            new("RALYH", "Ral Yatırım Holding", "holding", "Holding", false),
            new("REEDR", "Reeder Teknoloji", "teknoloji", "Teknoloji", false),
            new("RYGYO", "Reysaş GYO", "gayrimenkul", "Gayrimenkul", false),
            new("SAHOL", "Sabancı Holding", "holding", "Holding", true),
            new("SASA", "Sasa Polyester", "sanayi", "Sanayi", true),
            new("SELEC", "Selçuk Ecza", "saglik", "Sağlık", false),
            new("SISE", "Şişecam", "sanayi", "Sanayi", true),
            new("SKBNK", "Şekerbank", "bankacilik", "Bankacılık", false),
            new("SMRTG", "Smart Güneş", "enerji", "Enerji", false),
            new("SOKM", "Şok Marketler", "perakende", "Perakende", false),
            new("TABGD", "Tab Gıda", "gida", "Gıda", false),
            new("TAVHL", "TAV Havalimanları", "havacilik", "Havacılık", true),
            new("TCELL", "Turkcell", "teknoloji", "Teknoloji", true),
            new("THYAO", "Türk Hava Yolları", "havacilik", "Havacılık", true),
            new("TKFEN", "Tekfen Holding", "enerji", "Enerji", false),
            new("TOASO", "Tofaş", "otomotiv", "Otomotiv", true),
            new("TRALT", "Türk Altın İşletmeleri", "sanayi", "Sanayi", true),
            new("TRENJ", "Tera Yatırım Teknoloji", "teknoloji", "Teknoloji", false),
            new("TRMET", "Tureks Turunç Madencilik", "sanayi", "Sanayi", false),
            new("TSKB", "TSKB", "bankacilik", "Bankacılık", false),
            new("TTKOM", "Türk Telekom", "teknoloji", "Teknoloji", true),
            new("TTRAK", "Türk Traktör", "otomotiv", "Otomotiv", false),
            new("TUPRS", "Tüpraş", "enerji", "Enerji", true),
            new("TURSG", "Türkiye Sigorta", "holding", "Holding", false),
            new("ULKER", "Ülker", "gida", "Gıda", true),
            new("VAKBN", "VakıfBank", "bankacilik", "Bankacılık", false),
            new("VESTL", "Vestel", "sanayi", "Sanayi", false),
            new("YEOTK", "Yeo Teknoloji Enerji", "enerji", "Enerji", false),
            new("YKBNK", "Yapı Kredi", "bankacilik", "Bankacılık", true),
            new("ZOREN", "Zorlu Enerji", "enerji", "Enerji", false)
        };

        public static IReadOnlyCollection<string> Symbols => Stocks.Select(s => s.Symbol).ToArray();

        public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
        {
            var existingBySymbol = await context.BistStocks
                .ToDictionaryAsync(s => s.Symbol, StringComparer.OrdinalIgnoreCase, cancellationToken);

            foreach (var stock in Stocks)
            {
                if (existingBySymbol.TryGetValue(stock.Symbol, out var entity))
                {
                    entity.CompanyName = stock.CompanyName;
                    entity.SectorKey = stock.SectorKey;
                    entity.SectorName = stock.SectorName;
                    entity.IsBist30 = stock.IsBist30;
                    entity.IsActive = true;
                    entity.UpdatedAt = DateTime.UtcNow;
                    continue;
                }

                context.BistStocks.Add(new BistStock
                {
                    Symbol = stock.Symbol,
                    CompanyName = stock.CompanyName,
                    SectorKey = stock.SectorKey,
                    SectorName = stock.SectorName,
                    IsBist30 = stock.IsBist30,
                    IsActive = true
                });
            }

            var activeSymbols = Stocks.Select(s => s.Symbol).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var entity in existingBySymbol.Values.Where(s => !activeSymbols.Contains(s.Symbol) && s.IsActive))
            {
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        private sealed record StockSeed(
            string Symbol,
            string CompanyName,
            string SectorKey,
            string SectorName,
            bool IsBist30);
    }
}
