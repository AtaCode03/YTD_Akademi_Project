-- ==========================================
-- MODÜL 1: Borsa Temelleri (8 Ders) - HTML İçerik Güncellemeleri
-- ==========================================

-- Ders 1: Borsaya Giriş ve Tarihçe
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance</span>
                <h3 class="font-bold mb-2">Sermaye Oluşumu</h3>
                <p class="text-xs text-on-surface-variant">Şirketlerin büyüme için fon bulmasını sağlar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">İlk Borsalar</h3>
                <p class="text-xs text-on-surface-variant">17. Yüzyıl Amsterdam''''ından modern Wall Street''''e uzanan tarih.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_up</span>
                <h3 class="font-bold mb-2">Ekonomik Rolü</h3>
                <p class="text-xs text-on-surface-variant">Yatırımların ekonomiye kazandırılması ve likidite yaratımı.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 1;

-- Ders 2: Piyasa İşleyişi ve Aktörler
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">corporate_fare</span>
                <h3 class="font-bold mb-2">Aracı Kurumlar</h3>
                <p class="text-xs text-on-surface-variant">Yatırımcı emirlerini piyasaya ileten yetkili köprü kurumlar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">gavel</span>
                <h3 class="font-bold mb-2">Düzenleyici Kurumlar</h3>
                <p class="text-xs text-on-surface-variant">SPK gibi kurumların piyasa şeffaflığını sağlama görevi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance_wallet</span>
                <h3 class="font-bold mb-2">Takas ve Saklama</h3>
                <p class="text-xs text-on-surface-variant">Hisse ve nakit takasının yapıldığı güvenli altyapılar.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 2;

-- Ders 3: Temel Finansal Enstrümanlar
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">description</span>
                <h3 class="font-bold mb-2">Hisse Senetleri</h3>
                <p class="text-xs text-on-surface-variant">Şirket ortaklığına dayanan temel mülkiyet senetleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">request_quote</span>
                <h3 class="font-bold mb-2">Tahvil ve Bonolar</h3>
                <p class="text-xs text-on-surface-variant">Devlet veya şirketlere verilen faiz getirili borçlanma araçları.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">donut_large</span>
                <h3 class="font-bold mb-2">Yatırım Fonları (ETF)</h3>
                <p class="text-xs text-on-surface-variant">Birden çok varlığı barındıran çeşitlendirilmiş yatırım sepetleri.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 3;

-- Ders 4: Emir Tipleri ve Tahta Okuma
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">price_change</span>
                <h3 class="font-bold mb-2">Piyasa ve Limit Emir</h3>
                <p class="text-xs text-on-surface-variant">Anlık fiyattan alma ile belirli bir fiyattan alma farkı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shield</span>
                <h3 class="font-bold mb-2">Stop (Durdurma) Emirler</h3>
                <p class="text-xs text-on-surface-variant">Beklenmedik zararlardan korunmak için tetikleyici emirler.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">align_vertical_bottom</span>
                <h3 class="font-bold mb-2">Tahta ve Derinlik</h3>
                <p class="text-xs text-on-surface-variant">Alıcı ve satıcıların bekleyen emir kademelerini analiz etme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 4;

-- Ders 5: Halka Arz (IPO) Süreci
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">storefront</span>
                <h3 class="font-bold mb-2">Birincil Piyasa</h3>
                <p class="text-xs text-on-surface-variant">Hisselerin şirket tarafından ilk kez yatırımcıya satıldığı aşama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">sync_alt</span>
                <h3 class="font-bold mb-2">İkincil Piyasa</h3>
                <p class="text-xs text-on-surface-variant">Hisselerin borsa tahtasında yatırımcılar arası el değiştirmesi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">add_business</span>
                <h3 class="font-bold mb-2">Şirket Motivasyonu</h3>
                <p class="text-xs text-on-surface-variant">Borç ödeme, büyüme finansmanı veya marka bilinirliği yaratma.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 5;

-- Ders 6: Fiyat Oluşum Mekanizması
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">swap_vert</span>
                <h3 class="font-bold mb-2">Arz ve Talep</h3>
                <p class="text-xs text-on-surface-variant">Alıcı çoksa fiyatın artması, satıcı çoksa düşmesi mantığı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_up</span>
                <h3 class="font-bold mb-2">Boğa (Bull) Piyasası</h3>
                <p class="text-xs text-on-surface-variant">İyimserliğin hakim olduğu, fiyatların yükseliş trendinde olduğu dönem.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_down</span>
                <h3 class="font-bold mb-2">Ayı (Bear) Piyasası</h3>
                <p class="text-xs text-on-surface-variant">Kötümserliğin arttığı, fiyatların sürekli düştüğü daralma dönemi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 6;

-- Ders 7: Borsa Endeksleri
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">show_chart</span>
                <h3 class="font-bold mb-2">Endeks Nedir?</h3>
                <p class="text-xs text-on-surface-variant">Belirli hisselerin genel performansını ölçen barometre.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">flag</span>
                <h3 class="font-bold mb-2">Yerel Endeksler</h3>
                <p class="text-xs text-on-surface-variant">Türkiye piyasasının ana göstergeleri: BIST 100, BIST 30.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">Global Endeksler</h3>
                <p class="text-xs text-on-surface-variant">Dünya piyasalarına yön veren Nasdaq, S&P 500 ve Dow Jones.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 7;

-- Ders 8: İlk Adımlar ve İşlem Platformları
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">app_registration</span>
                <h3 class="font-bold mb-2">Hesap Açılışı</h3>
                <p class="text-xs text-on-surface-variant">Banka veya aracı kurumdan yatırım hesabı oluşturma süreci.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">terminal</span>
                <h3 class="font-bold mb-2">Platform Kullanımı</h3>
                <p class="text-xs text-on-surface-variant">Mobil veya web işlem ekranlarındaki menüleri tanıma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">done_all</span>
                <h3 class="font-bold mb-2">İlk İşleminiz</h3>
                <p class="text-xs text-on-surface-variant">Adım adım portföye ilk hissenin eklenmesi ve takibi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 1 AND DersNo = 8;
