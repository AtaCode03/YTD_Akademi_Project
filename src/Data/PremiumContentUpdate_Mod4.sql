-- ==========================================
-- MODÜL 4: Risk Yönetimi (6 Ders) - HTML İçerik Güncellemeleri
-- ==========================================

-- Ders 1: Risk ve Getiri Kavramı
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">fingerprint</span>
                <h3 class="font-bold mb-2">Yatırımcı Profili</h3>
                <p class="text-xs text-on-surface-variant">Muhafazakar, dengeli veya agresif: Hangi risk profiline aitsiniz?</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shield</span>
                <h3 class="font-bold mb-2">Sermaye Koruma</h3>
                <p class="text-xs text-on-surface-variant">Ana parayı korumanın, yüksek getiri kovalamaktan neden daha önemli olduğu.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">swap_calls</span>
                <h3 class="font-bold mb-2">Risk/Ödül Oranı</h3>
                <p class="text-xs text-on-surface-variant">Göze alınan 1 birim zarara karşılık en az 2-3 birim kar hedefleme mantığı.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 1;

-- Ders 2: Pozisyon Büyüklüğü Ayarlama
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">pie_chart</span>
            </span>
            Pozisyon Büyüklüğü Ayarlama
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir hisseye ne kadarlık bakiye ile girmeliyiz? Tek bir işlem yüzünden tüm kasanızı kaybetmemek için matematiksel pozisyon büyüklüğü stratejilerini öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">rule</span>
                <h3 class="font-bold mb-2">%1 - %2 Kuralı</h3>
                <p class="text-xs text-on-surface-variant">Tek bir işlem stop olursa toplam kasanın en fazla %1 veya %2''''sini kaybetme prensibi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">calculate</span>
                <h3 class="font-bold mb-2">Lot Hesaplama</h3>
                <p class="text-xs text-on-surface-variant">Stop mesafesine göre alınacak doğru hisse senedi adetini (lot) belirleme.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">scale</span>
                <h3 class="font-bold mb-2">Piramitleme</h3>
                <p class="text-xs text-on-surface-variant">İşlem kara geçtikçe güvenli noktalardan pozisyon büyüklüğünü artırma stratejisi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 2;

-- Ders 3: Stop-Loss ve Take-Profit Stratejileri
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">do_not_disturb_on</span>
            </span>
            Stop-Loss ve Take-Profit Stratejileri
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Zarar eden hisseyle evlenilmez! Zararı nerede keseceğinize (Stop-loss) ve kazancı nerede cebe indireceğinize (Take-profit) duygusal değil, teknik olarak karar verin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">gpp_bad</span>
                <h3 class="font-bold mb-2">Zarar Kes (Stop-Loss)</h3>
                <p class="text-xs text-on-surface-variant">Teknik destek kırılımlarının hemen altına yerleştirilen hayati sigorta.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">outbound</span>
                <h3 class="font-bold mb-2">İzleyen Stop (Trailing Stop)</h3>
                <p class="text-xs text-on-surface-variant">Fiyat yükseldikçe stop seviyesini yukarı taşıyarak kârı garantiye alma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">task_alt</span>
                <h3 class="font-bold mb-2">Kar Al (Take-Profit)</h3>
                <p class="text-xs text-on-surface-variant">Direnç bölgelerinde pozisyonun bir kısmını veya tamamını kapatıp nakte geçme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 3;

-- Ders 4: Portföy Çeşitlendirmesi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">category</span>
            </span>
            Portföy Çeşitlendirmesi (Diversification)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Tüm yumurtaları aynı sepete koymayın! Farklı varlık sınıflarına, sektörlere ve coğrafyalara yatırım yaparak riski nasıl dağıtacağınızı öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">view_comfy</span>
                <h3 class="font-bold mb-2">Varlık Dağılımı</h3>
                <p class="text-xs text-on-surface-variant">Sadece hisse değil; altın, tahvil veya döviz gibi farklı araçlarla sepet yapma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">domain</span>
                <h3 class="font-bold mb-2">Sektörel Dağılım</h3>
                <p class="text-xs text-on-surface-variant">Hem teknoloji, hem gıda, hem enerji sektörlerinden şirketler barındırma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">Coğrafi Çeşitlendirme</h3>
                <p class="text-xs text-on-surface-variant">Yerel piyasa risklerine karşı ABD veya Avrupa fonlarına portföyde yer verme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 4;

-- Ders 5: Korelasyon ve Hedging (Riskten Korunma)
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">compare_arrows</span>
            </span>
            Korelasyon ve Hedging (Riskten Korunma)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Piyasa çökerken bile portföyünüzü koruyabilirsiniz. Zıt hareket eden varlıkları (korelasyon) bulmayı ve portföyü düşüşlere karşı sigortalamayı (hedging) kavrayın.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">mediation</span>
                <h3 class="font-bold mb-2">Korelasyon Analizi</h3>
                <p class="text-xs text-on-surface-variant">Biri düşerken diğeri yükselen (negatif korelasyon) yatırım araçlarını eşleştirme.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">admin_panel_settings</span>
                <h3 class="font-bold mb-2">Hedging (Sigortalama) Mantığı</h3>
                <p class="text-xs text-on-surface-variant">Spot piyasada uzun, vadeli piyasada kısa pozisyon açarak riski sıfırlama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">contract</span>
                <h3 class="font-bold mb-2">VİOP ve Opsiyonlar</h3>
                <p class="text-xs text-on-surface-variant">Düşüş yönlü işlem açabileceğiniz türev piyasa araçlarının korunma amaçlı kullanımı.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 5;

-- Ders 6: Yatırım Psikolojisi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">psychology</span>
            </span>
            Yatırım Psikolojisi (Trading Psychology)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsadaki en büyük düşmanınız ekran değil, kendi zihninizdir! Korku, açgözlülük, FOMO gibi duygusal tuzakları aşarak çelik gibi bir disiplin inşa edin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">run_circle</span>
                <h3 class="font-bold mb-2">FOMO Tuzakları</h3>
                <p class="text-xs text-on-surface-variant">Fırsatı kaçırma korkusuyla (Fear Of Missing Out) zirveden hisse almanın tehlikeleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">mood_bad</span>
                <h3 class="font-bold mb-2">Panik ve Açgözlülük</h3>
                <p class="text-xs text-on-surface-variant">Düşüşlerde korkup dipte satmak veya yükselişlerde kar almayı unutmak.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">self_improvement</span>
                <h3 class="font-bold mb-2">İşlem Disiplini</h3>
                <p class="text-xs text-on-surface-variant">Duygularla değil, oluşturduğunuz strateji planına sadık kalarak mekanik robot gibi hareket etmek.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 6;
