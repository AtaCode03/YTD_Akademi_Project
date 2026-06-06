using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface INewsAnalysisService
    {
        HaberAnalizi Analyze(PiyasaHaberi haber);
        Task AnalyzeAndStoreAsync(IEnumerable<PiyasaHaberi> haberler, CancellationToken cancellationToken = default);
    }

    public class NewsAnalysisService : INewsAnalysisService
    {
        private static readonly string[] PositiveTerms =
        {
            "artti", "yukseldi", "rekor", "kar", "buyume", "ihracat", "guclendi", "pozitif",
            "destek", "yatirim", "anlasma", "temettu", "prim", "toparlandi", "iyilesme"
        };

        private static readonly string[] NegativeTerms =
        {
            "dustu", "azaldi", "zarar", "kriz", "negatif", "risk", "belirsizlik", "geriledi",
            "enflasyon", "faiz artisi", "sorusturma", "ceza", "iflas", "daralma", "savas"
        };

        private static readonly string[] ImportantTerms =
        {
            "tcmb", "merkez bankasi", "faiz", "enflasyon", "bist", "bist 100", "spk",
            "halka arz", "bilanco", "temettu", "fed", "kredi notu", "dolar", "kur"
        };

        private static readonly string[] ManipulativeTerms =
        {
            "kesin yukselecek", "garanti kazanc", "ucacak", "kacirmayin", "tavan olacak",
            "bedava para", "hemen alin", "kesin firsat"
        };

        private readonly ApplicationDbContext _context;

        public NewsAnalysisService(ApplicationDbContext context)
        {
            _context = context;
        }

        public HaberAnalizi Analyze(PiyasaHaberi haber)
        {
            var text = Normalize($"{haber.Baslik} {haber.Ozet}");
            var titleText = Normalize(haber.Baslik);
            var positiveScore = PositiveTerms.Count(term => text.Contains(term));
            var negativeScore = NegativeTerms.Count(term => text.Contains(term));
            var rawScore = positiveScore - negativeScore;
            var sentimentScore = Math.Clamp(rawScore / 5m, -1m, 1m);

            var sentiment = sentimentScore switch
            {
                >= 0.2m => "Pozitif",
                <= -0.2m => "Negatif",
                _ => "Notr"
            };

            var importance = ImportantTerms.Count(term => text.Contains(term));
            importance += haber.Kategori is "Makro" or "Sirket" or "Regulasyon" ? 1 : 0;
            importance = Math.Clamp(importance, 1, 5);

            var isManipulative = ManipulativeTerms.Any(term => text.Contains(term));
            var hasUsableTitle = titleText.Length >= 25 && CountWords(titleText) >= 4;
            var hasUsableBody = text.Length >= 60 && CountWords(text) >= 6;
            var isLowQuality = !hasUsableTitle && !hasUsableBody;
            var reason = isManipulative
                ? "Manipulatif ifade tespit edildi."
                : isLowQuality
                    ? "Metin kisa veya dusuk bilgi yogunluguna sahip."
                    : null;

            return new HaberAnalizi
            {
                PiyasaHaberiId = haber.Id,
                Sentiment = sentiment,
                SentimentScore = decimal.Round(sentimentScore, 4),
                OnemDerecesi = importance,
                IsManipulative = isManipulative,
                IsLowQuality = isLowQuality,
                FilterReason = reason,
                AnalyzedAt = DateTime.UtcNow
            };
        }

        public async Task AnalyzeAndStoreAsync(IEnumerable<PiyasaHaberi> haberler, CancellationToken cancellationToken = default)
        {
            foreach (var haber in haberler)
            {
                var existing = await _context.HaberAnalizleri
                    .FirstOrDefaultAsync(a => a.PiyasaHaberiId == haber.Id, cancellationToken);
                var analysis = Analyze(haber);

                if (existing == null)
                {
                    _context.HaberAnalizleri.Add(analysis);
                }
                else
                {
                    existing.Sentiment = analysis.Sentiment;
                    existing.SentimentScore = analysis.SentimentScore;
                    existing.OnemDerecesi = analysis.OnemDerecesi;
                    existing.IsManipulative = analysis.IsManipulative;
                    existing.IsLowQuality = analysis.IsLowQuality;
                    existing.FilterReason = analysis.FilterReason;
                    existing.AnalyzedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private static string Normalize(string text)
        {
            return text
                .ToLowerInvariant()
                .Replace('ı', 'i')
                .Replace('ğ', 'g')
                .Replace('ü', 'u')
                .Replace('ş', 's')
                .Replace('ö', 'o')
                .Replace('ç', 'c');
        }

        private static int CountWords(string text)
        {
            return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
