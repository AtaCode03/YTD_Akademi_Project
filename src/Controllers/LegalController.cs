using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YTDAkademi.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class LegalController : ControllerBase
    {
        [HttpGet("{documentType}")]
        public IActionResult GetDocument(string documentType)
        {
            if (documentType == "kvkk")
            {
                var kvkkContent = @"
                    <h2 class='text-emerald text-2xl font-bold mb-6 font-display'>KVKK Veri Gizliliği Politikası</h2>
                    <div class='space-y-4 text-on-surface-variant text-sm font-body leading-relaxed'>
                        <p class='text-white font-bold text-base'>1. Veri Sorumlusunun Kimliği</p>
                        <p>YTD Akademi (""Şirket"" olarak anılacaktır) olarak, simülasyon ve finansal öğrenim deneyimini size sunarken, Kişisel Verilerin Korunması Kanunu (KVKK) uyarınca veri sorumlusu sıfatıyla hareket etmekteyiz.</p>
                        
                        <p class='text-white font-bold text-base mt-6'>2. İşlenen Kişisel Verileriniz ve İşlenme Amaçları</p>
                        <p>Sizlere simüle edilmiş bir piyasa ortamı sağlayabilmek adına:</p>
                        <ul class='list-disc ml-6 space-y-2 text-emerald-light/80'>
                            <li><strong>Kimlik ve İletişim Bilgileriniz:</strong> Simülasyon hesabı oluşturmak ve hesap güvenliğini sağlamak amacıyla.</li>
                            <li><strong>İşlem Verileriniz:</strong> Simülasyon içerisindeki portföy dağılımları, işlem geçmişi ve analizler, eğitim performansınızı değerlendirmek amacıyla.</li>
                        </ul>

                        <p class='text-white font-bold text-base mt-6'>3. Veri Güvenliği Standardı</p>
                        <p>Tüm verileriniz AES-256 standartlarında şifrelenmekte olup, finansal simülasyon ortamının dışarısındaki üçüncü şahıs kurum ve kuruluşlarla hiçbir ticari amaçla <u>kesinlikle</u> paylaşılmamaktadır.</p>

                        <p class='text-white font-bold text-base mt-6'>4. Analitik ve İzleme</p>
                        <p>Platform üzerindeki davranışsal finans verileriniz, <strong class='text-emerald'>YTD Bot</strong> yapay zeka analizlerinde, yalnızca kullanıcı isimlerinden bağımsız ""anonim"" havuz verisi olarak kullanılmaktadır.</p>
                    </div>
                ";
                return Content(kvkkContent, "text/html");
            }
            else if (documentType == "yasal")
            {
                var yasalContent = @"
                    <h2 class='text-emerald text-2xl font-bold mb-6 font-display'>Yasal Uyarı (Disclaimer)</h2>
                    <div class='space-y-5 text-on-surface-variant text-sm font-body leading-relaxed border-l-4 border-emerald pl-5 bg-emerald/5 p-4 rounded-r-lg'>
                        <div>
                            <p class='text-white font-bold text-base mb-2'>DİKKAT: Sermaye Piyasası Kurulu (SPK) Bildirimi</p>
                            <p>Burada yer alan yatırım bilgi, yorum ve tavsiyeleri <strong>yatırım danışmanlığı kapsamında değildir.</strong> Yatırım danışmanlığı hizmeti; aracı kurumlar, portföy yönetim şirketleri, mevduat kabul etmeyen bankalar ile müşteri arasında imzalanacak yatırım danışmanlığı sözleşmesi çerçevesinde sunulmaktadır.</p>
                        </div>
                        
                        <div class='mt-6'>
                            <p class='text-white font-bold text-base mb-2'>Simülasyon Çerçevesi</p>
                            <p>YTD Akademi bünyesinde sunulan 100.000 TL bakiye, algoritmik analizler, portföy getirileri ve YTD Bot tahminleri <strong>tamamen asenkron ve kurgusal simülasyonlardan</strong> ibarettir.</p>
                        </div>
                        <ul class='list-disc ml-6 space-y-3 text-red-400 mt-4 rounded p-4 bg-red-400/5'>
                            <li>Uygulama üzerinden <u>gerçek para ile işlem yapılamaz.</u></li>
                            <li>Zarar telafisi veya kazanç garantisi söz konusu dahi olamaz.</li>
                            <li>Tarihsel veriler kullanılarak oluşturulan makine öğrenmesi modelleri, piyasanın gelecekteki yönünü %100 doğrulukla tahmin edemez.</li>
                        </ul>
                        
                        <p class='pt-4 italic text-emerald-light/60 border-t border-emerald/20 mt-6'>Kayıt olduğunuz andan itibaren bu riskleri tamamen anlamış ve platformun sadece 'Eğitim Amaçlı' kullanıldığını kabul etmiş sayılırsınız.</p>
                    </div>
                ";
                return Content(yasalContent, "text/html");
            }

            return NotFound();
        }
    }
}
