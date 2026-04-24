-- =============================================
-- YTD AKADEMİ - TÜM İÇERİK VE KARAKTER DÜZELTME SCRİPTİ
-- =============================================
-- Bu script, ders içeriklerindeki Türkçe karakter sorunlarını (Unicode) 
-- düzeltmek ve HTML yapılarını premium bento grid formatına güncellemek için tasarlanmıştır.

-- MODÜL 1: Borsa Temelleri
-- ---------------------------------------------
UPDATE EgitimDersleri SET Baslik = N'Borsaya Giriş ve Tarihçe', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">history_edu</span>
            </span>
            Borsaya Giriş ve Tarihçe
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Modern ekonominin kalbi olan borsa; hisse senetleri, tahviller ve emtianın alınıp satıldığı organize bir pazar yeridir. Tarihsel kökenlerinden günümüze yolculuğunu keşfedin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance</span>
                <h3 class="font-bold mb-2">Sermaye Oluşumu</h3>
                <p class="text-xs text-on-surface-variant">Şirketlerin büyüme için fon bulmasını sağlar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">İlk Borsalar</h3>
                <p class="text-xs text-on-surface-variant">17. Yüzyıl Amsterdam''ından modern Wall Street''e uzanan tarih.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_up</span>
                <h3 class="font-bold mb-2">Ekonomik Rolü</h3>
                <p class="text-xs text-on-surface-variant">Yatırımların ekonomiye kazandırılması ve likidite yaratımı.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 1;

UPDATE EgitimDersleri SET Baslik = N'Piyasa İşleyişi ve Aktörler', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">groups</span>
            </span>
            Piyasa İşleyişi ve Aktörler
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsada işlemlerin nasıl gerçekleştiğini ve piyasa ekosistemindeki alıcı, satıcı, aracı kurum ve denetçilerin rollerini öğrenin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">corporate_fare</span>
                <h3 class="font-bold mb-2">Aracı Kurumlar</h3>
                <p class="text-xs text-on-surface-variant">Yatırımcı emirlerini piyasaya ileten yetkili köprü kurumlar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">gavel</span>
                <h3 class="font-bold mb-2">Düzenleyici Kurumlar</h3>
                <p class="text-xs text-on-surface-variant">SPK gibi kurumların piyasa şeffaflığını sağlama görevi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance_wallet</span>
                <h3 class="font-bold mb-2">Takas ve Saklama</h3>
                <p class="text-xs text-on-surface-variant">Hisse ve nakit takasının yapıldığı güvenli altyapılar.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 2;

UPDATE EgitimDersleri SET Baslik = N'Temel Finansal Enstrümanlar', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">pie_chart</span>
            </span>
            Temel Finansal Enstrümanlar
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Sadece hisse senedi değil! Borsada işlem gören tahvil, bono ve yatırım fonu (ETF) gibi farklı varlık sınıflarını tanıyın.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">description</span>
                <h3 class="font-bold mb-2">Hisse Senetleri</h3>
                <p class="text-xs text-on-surface-variant">Şirket ortaklığına dayanan temel mülkiyet senetleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">request_quote</span>
                <h3 class="font-bold mb-2">Tahvil ve Bonolar</h3>
                <p class="text-xs text-on-surface-variant">Devlet veya şirketlere verilen faiz getirili borçlanma araçları.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">donut_large</span>
                <h3 class="font-bold mb-2">Yatırım Fonları (ETF)</h3>
                <p class="text-xs text-on-surface-variant">Birden çok varlığı barındıran çeşitlendirilmiş yatırım sepetleri.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 3;

UPDATE EgitimDersleri SET Baslik = N'Emir Tipleri ve Tahta Okuma', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">format_list_numbered</span>
            </span>
            Emir Tipleri ve Tahta Okuma
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsada işlem yaparken kullandığımız emir türleri ve piyasa derinliği (tahta) ekranının nasıl okunacağı hakkında pratik bilgiler.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">price_change</span>
                <h3 class="font-bold mb-2">Piyasa ve Limit Emir</h3>
                <p class="text-xs text-on-surface-variant">Anlık fiyattan alma ile belirli bir fiyattan alma farkı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shield</span>
                <h3 class="font-bold mb-2">Stop (Durdurma) Emirler</h3>
                <p class="text-xs text-on-surface-variant">Beklenmedik zararlardan korunmak için tetikleyici emirler.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">align_vertical_bottom</span>
                <h3 class="font-bold mb-2">Tahta ve Derinlik</h3>
                <p class="text-xs text-on-surface-variant">Alıcı ve satıcıların bekleyen emir kademelerini analiz etme.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 4;

UPDATE EgitimDersleri SET Baslik = N'Halka Arz (IPO) Süreci', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">rocket_launch</span>
            </span>
            Halka Arz (IPO) Süreci
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir şirket neden borsaya açılır? Halka arz (IPO) süreci nasıl işler ve yatırımcılar için ne gibi fırsatlar sunar?</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">storefront</span>
                <h3 class="font-bold mb-2">Birincil Piyasa</h3>
                <p class="text-xs text-on-surface-variant">Hisselerin şirket tarafından ilk kez yatırımcıya satıldığı aşama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">sync_alt</span>
                <h3 class="font-bold mb-2">İkincil Piyasa</h3>
                <p class="text-xs text-on-surface-variant">Hisselerin borsa tahtasında yatırımcılar arası el değiştirmesi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">add_business</span>
                <h3 class="font-bold mb-2">Şirket Motivasyonu</h3>
                <p class="text-xs text-on-surface-variant">Borç ödeme, büyüme finansmanı veya marka bilinirliği yaratma.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 5;

UPDATE EgitimDersleri SET Baslik = N'Fiyat Oluşum Mekanizması', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">balance</span>
            </span>
            Fiyat Oluşum Mekanizması
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsada fiyatlar neye göre düşer veya yükselir? Arz-talep dengesi ve piyasa psikolojisinin fiyatlamalara etkisi.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">swap_vert</span>
                <h3 class="font-bold mb-2">Arz ve Talep</h3>
                <p class="text-xs text-on-surface-variant">Alıcı çoksa fiyatın artması, satıcı çoksa düşmesi mantığı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_up</span>
                <h3 class="font-bold mb-2">Boğa (Bull) Piyasası</h3>
                <p class="text-xs text-on-surface-variant">İyimserliğin hakim olduğu, fiyatların yükseliş trendinde olduğu dönem.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_down</span>
                <h3 class="font-bold mb-2">Ayı (Bear) Piyasası</h3>
                <p class="text-xs text-on-surface-variant">Kötümserliğin arttığı, fiyatların sürekli düştüğü daralma dönemi.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 6;

UPDATE EgitimDersleri SET Baslik = N'Borsa Endeksleri', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">leaderboard</span>
            </span>
            Borsa Endeksleri
        </h2>
        <p class="text-on-surface-variant leading-relaxed">BIST 100 veya S&P 500 ne anlama gelir? Piyasaların genel sağlığını ölçen endekslerin mantığını ve hesaplamasını öğrenin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">show_chart</span>
                <h3 class="font-bold mb-2">Endeks Nedir?</h3>
                <p class="text-xs text-on-surface-variant">Belirli hisselerin genel performansını ölçen barometre.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">flag</span>
                <h3 class="font-bold mb-2">Yerel Endeksler</h3>
                <p class="text-xs text-on-surface-variant">Türkiye piyasasının ana göstergeleri: BIST 100, BIST 30.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">Global Endeksler</h3>
                <p class="text-xs text-on-surface-variant">Dünya piyasalarına yön veren Nasdaq, S&P 500 ve Dow Jones.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 7;

UPDATE EgitimDersleri SET Baslik = N'İlk Adımlar ve İşlem Platformları', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">touch_app</span>
            </span>
            İlk Adımlar ve İşlem Platformları
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Teoriden pratiğe geçiş zamanı! Yatırım hesabı açılışı, aracı kurum platformlarının kullanımı ve ilk alım-satım işleminiz.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">app_registration</span>
                <h3 class="font-bold mb-2">Hesap Açılışı</h3>
                <p class="text-xs text-on-surface-variant">Banka veya aracı kurumdan yatırım hesabı oluşturma süreci.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">terminal</span>
                <h3 class="font-bold mb-2">Platform Kullanımı</h3>
                <p class="text-xs text-on-surface-variant">Mobil veya web işlem ekranlarındaki menüleri tanıma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">done_all</span>
                <h3 class="font-bold mb-2">İlk İşleminiz</h3>
                <p class="text-xs text-on-surface-variant">Adım adım portföye ilk hissenin eklenmesi ve takibi.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 1 AND DersNo = 8;

-- MODÜL 2: Teknik Analiz
-- ---------------------------------------------
UPDATE EgitimDersleri SET Baslik = N'Teknik Analize Giriş ve Dow Teorisi', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">query_stats</span>
            </span>
            Teknik Analize Giriş ve Dow Teorisi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Geçmiş fiyat hareketlerini inceleyerek geleceği öngörebilir miyiz? Teknik analizin temel felsefesini ve piyasaların babası sayılan Dow Teorisini keşfedin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">foundation</span>
                <h3 class="font-bold mb-2">Temel Varsayımlar</h3>
                <p class="text-xs text-on-surface-variant">Fiyat her şeyi içerir ve tarih tekerrürden ibarettir mantığı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">timeline</span>
                <h3 class="font-bold mb-2">Trend Kavramı</h3>
                <p class="text-xs text-on-surface-variant">Piyasaların rastgele değil, belirli trendler içinde hareket etmesi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">psychology</span>
                <h3 class="font-bold mb-2">Piyasa Psikolojisi</h3>
                <p class="text-xs text-on-surface-variant">Kitle psikolojisinin grafikler üzerinde bıraktığı izler.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 2 AND DersNo = 1;

UPDATE EgitimDersleri SET Baslik = N'Grafik Türleri ve Zaman Dilimleri', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">candlestick_chart</span>
            </span>
            Grafik Türleri ve Zaman Dilimleri
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Fiyatları görselleştirmenin en iyi yolları nelerdir? Farklı grafik tiplerini okumayı ve işlem stratejinize uygun periyotları seçmeyi öğrenin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">show_chart</span>
                <h3 class="font-bold mb-2">Çizgi Grafik</h3>
                <p class="text-xs text-on-surface-variant">Sadece kapanış fiyatlarını baz alan en sade gösterim şekli.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">water_drop</span>
                <h3 class="font-bold mb-2">Mum Grafikler</h3>
                <p class="text-xs text-on-surface-variant">Açılış, kapanış, en yüksek ve en düşük değerlerin tümünü sunan yapı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">schedule</span>
                <h3 class="font-bold mb-2">Zaman Dilimleri</h3>
                <p class="text-xs text-on-surface-variant">1 dakikalıktan aylığa kadar grafikleri çoklu periyotlarla okuma.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 2 AND DersNo = 2;

UPDATE EgitimDersleri SET Baslik = N'Destek, Direnç ve Trend Çizgileri', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">architecture</span>
            </span>
            Destek, Direnç ve Trend Çizgileri
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Fiyatlar neden bazı seviyelerden geri döner? Alıcıların ve satıcıların yoğunlaştığı görünmez duvarları nasıl tespit edeceğinizi kavrayın.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">horizontal_rule</span>
                <h3 class="font-bold mb-2">Destek ve Direnç</h3>
                <p class="text-xs text-on-surface-variant">Fiyatın düşüşünü engelleyen taban ve yükselişini engelleyen tavan seviyeler.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">call_made</span>
                <h3 class="font-bold mb-2">Trend Çizgileri</h3>
                <p class="text-xs text-on-surface-variant">Yükselen dipleri veya düşen tepeleri birleştirerek yön bulma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">published_with_changes</span>
                <h3 class="font-bold mb-2">Rol Değişimi</h3>
                <p class="text-xs text-on-surface-variant">Kırılan bir direncin desteğe, kırılan desteğin dirence dönüşmesi.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 2 AND DersNo = 3;

-- MODÜL 3: Temel Analiz
-- ---------------------------------------------
UPDATE EgitimDersleri SET Baslik = N'Temel Analize Giriş', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">troubleshoot</span>
            </span>
            Temel Analize Giriş
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir hisseyi alırken aslında bir şirkete ortak olursunuz. Şirketin içsel değerini bulmak için yukarıdan aşağıya (Makro) ve aşağıdan yukarıya (Mikro) analiz yaklaşımlarını öğrenin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">Yukarıdan Aşağıya Analiz</h3>
                <p class="text-xs text-on-surface-variant">Önce dünya ve ülke ekonomisi, sonra sektör, en son şirket seçimi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">zoom_in</span>
                <h3 class="font-bold mb-2">Aşağıdan Yukarıya Analiz</h3>
                <p class="text-xs text-on-surface-variant">Doğrudan ucuz veya kaliteli şirketi bulup makro şartlara uydurma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">diamond</span>
                <h3 class="font-bold mb-2">İçsel Değer</h3>
                <p class="text-xs text-on-surface-variant">Fiyatın piyasada ne olduğu değil, şirketin gerçekte ne kadar ettiği.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 3 AND DersNo = 1;

UPDATE EgitimDersleri SET Baslik = N'Makroekonomi ve Sektör Analizi', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">language</span>
            </span>
            Makroekonomi ve Sektör Analizi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Ekonomik göstergeler borsayı nasıl etkiler? Faiz oranları, enflasyon ve GSYH büyümesi gibi makro verileri okuyarak doğru sektörü seçin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">percent</span>
                <h3 class="font-bold mb-2">Faiz ve Enflasyon Etkisi</h3>
                <p class="text-xs text-on-surface-variant">Merkez bankası kararlarının hisse senedi piyasasına doğrudan etkisi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">domain</span>
                <h3 class="font-bold mb-2">Sektör Döngüleri</h3>
                <p class="text-xs text-on-surface-variant">Ekonomik daralma veya büyüme evrelerinde hangi sektörlerin öne çıktığı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance</span>
                <h3 class="font-bold mb-2">Büyüme (GSYH) Verileri</h3>
                <p class="text-xs text-on-surface-variant">Ülkenin genel üretim hacminin şirket karlılıklarına yansıması.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 3 AND DersNo = 2;

-- MODÜL 4: Risk Yönetimi
-- ---------------------------------------------
UPDATE EgitimDersleri SET Baslik = N'Risk ve Getiri Kavramı', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">security</span>
            </span>
            Risk ve Getiri Kavramı
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsada ilk kural para kazanmak değil, parayı kaybetmemektir (Sermaye Koruma). Yatırımcı profilinizi belirleyerek ne kadar risk alabileceğinizi hesaplayın.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">fingerprint</span>
                <h3 class="font-bold mb-2">Yatırımcı Profili</h3>
                <p class="text-xs text-on-surface-variant">Muhafazakar, dengeli veya agresif: Hangi risk profiline aitsiniz?</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shield</span>
                <h3 class="font-bold mb-2">Sermaye Koruma</h3>
                <p class="text-xs text-on-surface-variant">Ana parayı korumanın, yüksek getiri kovalamaktan neden daha önemli olduğu.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">swap_calls</span>
                <h3 class="font-bold mb-2">Risk/Ödül Oranı</h3>
                <p class="text-xs text-on-surface-variant">Göze alınan 1 birim zarara karşılık en az 2-3 birim kar hedefleme mantığı.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 4 AND DersNo = 1;

UPDATE EgitimDersleri SET Baslik = N'Yatırım Psikolojisi', Icerik = N'
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-12 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">psychology</span>
            </span>
            Yatırım Psikolojisi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsadaki en büyük düşmanınız ekran değil, kendi zihninizdir! Korku, açgözlülük, FOMO gibi duygusal tuzakları aşarak çelik gibi bir disiplin inşa edin.</p>
    </div>
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">run_circle</span>
                <h3 class="font-bold mb-2">FOMO Tuzakları</h3>
                <p class="text-xs text-on-surface-variant">Fırsatı kaçırma korkusuyla (Fear Of Missing Out) zirveden hisse almanın tehlikeleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">mood_bad</span>
                <h3 class="font-bold mb-2">Panik ve Açgözlülük</h3>
                <p class="text-xs text-on-surface-variant">Düşüşlerde korkup dipte satmak veya yükselişlerde kar almayı unutmak.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center text-sm">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">self_improvement</span>
                <h3 class="font-bold mb-2">İşlem Disiplini</h3>
                <p class="text-xs text-on-surface-variant">Duygularla değil, oluşturduğunuz strateji planına sadık kalarak mekanik robot gibi hareket etmek.</p>
            </div>
        </div>
    </div>
</div>
' WHERE ModulNo = 4 AND DersNo = 6;
