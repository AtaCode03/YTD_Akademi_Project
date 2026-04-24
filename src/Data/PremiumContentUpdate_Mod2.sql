-- ==========================================
-- MODÜL 2: Teknik Analiz (12 Ders) - HTML İçerik Güncellemeleri
-- ==========================================

-- Ders 1: Teknik Analize Giriş ve Dow Teorisi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">foundation</span>
                <h3 class="font-bold mb-2">Temel Varsayımlar</h3>
                <p class="text-xs text-on-surface-variant">Fiyat her şeyi içerir ve tarih tekerrürden ibarettir mantığı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">timeline</span>
                <h3 class="font-bold mb-2">Trend Kavramı</h3>
                <p class="text-xs text-on-surface-variant">Piyasaların rastgele değil, belirli trendler içinde hareket etmesi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">psychology</span>
                <h3 class="font-bold mb-2">Piyasa Psikolojisi</h3>
                <p class="text-xs text-on-surface-variant">Kitle psikolojisinin grafikler üzerinde bıraktığı izler.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 1;

-- Ders 2: Grafik Türleri ve Zaman Dilimleri
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">show_chart</span>
                <h3 class="font-bold mb-2">Çizgi Grafik</h3>
                <p class="text-xs text-on-surface-variant">Sadece kapanış fiyatlarını baz alan en sade gösterim şekli.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">water_drop</span>
                <h3 class="font-bold mb-2">Mum Grafikler</h3>
                <p class="text-xs text-on-surface-variant">Açılış, kapanış, en yüksek ve en düşük değerlerin tümünü sunan yapı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">schedule</span>
                <h3 class="font-bold mb-2">Zaman Dilimleri (Timeframes)</h3>
                <p class="text-xs text-on-surface-variant">1 dakikalıktan aylığa kadar grafikleri çoklu periyotlarla okuma.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 2;

-- Ders 3: Destek, Direnç ve Trend Çizgileri
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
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
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">horizontal_rule</span>
                <h3 class="font-bold mb-2">Destek ve Direnç</h3>
                <p class="text-xs text-on-surface-variant">Fiyatın düşüşünü engelleyen taban ve yükselişini engelleyen tavan seviyeler.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">call_made</span>
                <h3 class="font-bold mb-2">Trend Çizgileri</h3>
                <p class="text-xs text-on-surface-variant">Yükselen dipleri veya düşen tepeleri birleştirerek yön bulma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">published_with_changes</span>
                <h3 class="font-bold mb-2">Rol Değişimi</h3>
                <p class="text-xs text-on-surface-variant">Kırılan bir direncin desteğe, kırılan desteğin dirence dönüşmesi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 3;

-- Ders 4: Temel Mum Formasyonları
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">local_fire_department</span>
            </span>
            Temel Mum Formasyonları
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Mumlar bize ne anlatıyor? Tekli ve ikili mum yapılarını okuyarak piyasadaki alıcı-satıcı savaşının anlık galibini belirleyin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">balance</span>
                <h3 class="font-bold mb-2">Doji ve Kararsızlık</h3>
                <p class="text-xs text-on-surface-variant">Açılış ve kapanışın aynı olduğu, piyasanın yön aradığı anlar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">hardware</span>
                <h3 class="font-bold mb-2">Çekiç (Hammer)</h3>
                <p class="text-xs text-on-surface-variant">Düşüş trendinin sonunda oluşan güçlü bir dönüş sinyali.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">settings_overscan</span>
                <h3 class="font-bold mb-2">Yutan Formasyonlar</h3>
                <p class="text-xs text-on-surface-variant">Önceki mumu tamamen yutan gövdelerle trend değişimi tespiti.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 4;

-- Ders 5: Klasik Grafik Formasyonları (Dönüş)
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">u_turn_left</span>
            </span>
            Klasik Grafik Formasyonları (Dönüş)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Büyük trend değişimleri aniden olmaz. Bir trendin gücünü kaybettiğini ve tersine döneceğini gösteren büyük resimdeki formasyonları öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">landscape</span>
                <h3 class="font-bold mb-2">Omuz Baş Omuz (OBO)</h3>
                <p class="text-xs text-on-surface-variant">Yükselişin sona erdiğini müjdeleyen en güvenilir tepe formasyonu.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">join_inner</span>
                <h3 class="font-bold mb-2">İkili Tepe ve Dip</h3>
                <p class="text-xs text-on-surface-variant">Aynı seviyede iki kez reddedilen fiyatların yarattığı "W" ve "M" yapıları.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">straighten</span>
                <h3 class="font-bold mb-2">Boyun Çizgisi Kırılımı</h3>
                <p class="text-xs text-on-surface-variant">Dönüş formasyonlarının teyit edildiği kritik kırılım noktası.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 5;

-- Ders 6: Klasik Grafik Formasyonları (Devam)
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">fast_forward</span>
            </span>
            Klasik Grafik Formasyonları (Devam)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Piyasalar bazen soluklanmak için duraklar. Mevcut trendin kısa bir moladan sonra kaldığı yerden devam edeceğini gösteren yapıları tanıyın.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">change_history</span>
                <h3 class="font-bold mb-2">Üçgen Formasyonları</h3>
                <p class="text-xs text-on-surface-variant">Simetrik, yükselen ve alçalan üçgenlerde sıkışma ve patlama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">tour</span>
                <h3 class="font-bold mb-2">Bayrak ve Flama</h3>
                <p class="text-xs text-on-surface-variant">Sert hareketler sonrası oluşan kısa süreli konsolidasyon (dinlenme) süreçleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">filter_list</span>
                <h3 class="font-bold mb-2">Takoz (Wedge)</h3>
                <p class="text-xs text-on-surface-variant">Daralan açılarla ilerleyen ve kırılım yönünde sert hareket getiren yapılar.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 6;

-- Ders 7: Hareketli Ortalamalar
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">moving</span>
            </span>
            Hareketli Ortalamalar (Moving Averages)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Fiyatlardaki anlık dalgalanmaları filtreleyip ana yönü görmek için kullanılan en popüler teknik göstergeleri inceleyin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">functions</span>
                <h3 class="font-bold mb-2">SMA ve EMA</h3>
                <p class="text-xs text-on-surface-variant">Basit ve Üstel ortalamalar arasındaki farklar ve kullanım alanları.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">dynamic_feed</span>
                <h3 class="font-bold mb-2">Dinamik Destek/Direnç</h3>
                <p class="text-xs text-on-surface-variant">Ortalamaların fiyatlara nasıl esnek bir taban veya tavan oluşturduğu.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">clear_all</span>
                <h3 class="font-bold mb-2">Kesişim Stratejileri</h3>
                <p class="text-xs text-on-surface-variant">Golden Cross (Altın Kesişim) ve Death Cross (Ölüm Kesişimi) ile al/sat sinyalleri.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 7;

-- Ders 8: Momentum ve Osilatörler
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">vibration</span>
            </span>
            Momentum ve Osilatörler
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir arabanın hız göstergesi gibi piyasanın da bir hızı vardır. Fiyatın aşırı alındığını veya aşırı satıldığını gösteren indikatörleri okuyun.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">speed</span>
                <h3 class="font-bold mb-2">RSI İndikatörü</h3>
                <p class="text-xs text-on-surface-variant">Göreceli Güç Endeksi ile 30 ve 70 seviyeleri arasındaki aşırılıkları yakalama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">bar_chart</span>
                <h3 class="font-bold mb-2">MACD Kullanımı</h3>
                <p class="text-xs text-on-surface-variant">Trend dönüşlerini momentum kaybı üzerinden hesaplayan güçlü araç.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">compare_arrows</span>
                <h3 class="font-bold mb-2">Uyumsuzluklar (Divergence)</h3>
                <p class="text-xs text-on-surface-variant">Fiyat yeni tepe yaparken indikatörün yapamaması (Gizli tuzakları bulma).</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 8;

-- Ders 9: Volatilite İndikatörleri
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">blur_on</span>
            </span>
            Volatilite İndikatörleri
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Piyasa ne kadar hareketli? Oynaklığı (volatilite) ölçerek riskinizi nasıl yöneteceğinizi ve patlama noktalarını nasıl öngöreceğinizi keşfedin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">compress</span>
                <h3 class="font-bold mb-2">Bollinger Bantları</h3>
                <p class="text-xs text-on-surface-variant">Fiyatın sıkıştığı ve sert hareketin yaklaştığı noktaları bant daralması ile anlama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">straighten</span>
                <h3 class="font-bold mb-2">ATR (Ortalama Gerçek Aralık)</h3>
                <p class="text-xs text-on-surface-variant">Varlığın günlük ortalama hareket mesafesini ölçerek doğru stop-loss koyma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">expand</span>
                <h3 class="font-bold mb-2">Volatilite Kırılımları</h3>
                <p class="text-xs text-on-surface-variant">Sakinlikten fırtınaya geçiş anlarında fırsat yakalama stratejileri.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 9;

-- Ders 10: Hacim Analizi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">equalizer</span>
            </span>
            Hacim Analizi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Fiyat yükseliyor ama alıcılar gerçekten istekli mi? Piyasaya giren para miktarını ve işlem adetlerini okuyarak sahte hareketleri filtreleyin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">signal_cellular_alt</span>
                <h3 class="font-bold mb-2">Hacim ve Fiyat İlişkisi</h3>
                <p class="text-xs text-on-surface-variant">Trendleri onaylayan yüksek hacim ve şüphe uyandıran düşük hacim hareketleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">battery_charging_full</span>
                <h3 class="font-bold mb-2">Kırılımların Teyidi</h3>
                <p class="text-xs text-on-surface-variant">Bir direnç kırılırken hacim çubuklarının bize söylediği sırlar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">stacked_bar_chart</span>
                <h3 class="font-bold mb-2">OBV İndikatörü</h3>
                <p class="text-xs text-on-surface-variant">On-Balance Volume ile fiyattan önce kurumsal para giriş/çıkışını tespit etme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 10;

-- Ders 11: Fibonacci Araçları
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">grid_goldenratio</span>
            </span>
            Fibonacci Araçları
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Matematiğin doğadaki altın oranı borsada nasıl çalışır? Fiyatların düzeltme yapacağı derinlikleri ve gideceği hedefleri nokta atışı belirleyin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">stairs</span>
                <h3 class="font-bold mb-2">Düzeltme (Retracement)</h3>
                <p class="text-xs text-on-surface-variant">Yükselen bir varlık düştüğünde nerelerden (0.618 - 0.5) tepki alabilir?</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">ads_click</span>
                <h3 class="font-bold mb-2">Uzatma (Extension)</h3>
                <p class="text-xs text-on-surface-variant">Tarihi zirvesini geçen hisselerde kar alma hedefleri nasıl hesaplanır?</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">polyline</span>
                <h3 class="font-bold mb-2">Doğru Çizim Teknikleri</h3>
                <p class="text-xs text-on-surface-variant">Grafik üzerinde doğru dipten doğru tepeye Fibonacci çekme pratikleri.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 11;

-- Ders 12: Strateji Oluşturma
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">extension</span>
            </span>
            Strateji Oluşturma
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Öğrendiğiniz tüm araçları birleştirme vakti! Kendinize özel, kuralları net olan ve piyasada test edilmiş bir al-sat sistemi (Trading System) inşa edin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">checklist</span>
                <h3 class="font-bold mb-2">Sistem Kuralları</h3>
                <p class="text-xs text-on-surface-variant">Ne zaman almalıyım? Ne zaman satmalıyım? Duygulardan arınmış kurallar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">fact_check</span>
                <h3 class="font-bold mb-2">Çoklu Teyit (Confluence)</h3>
                <p class="text-xs text-on-surface-variant">Destek, Fibonacci ve RSI gibi 3 farklı aracın aynı anda sinyal vermesini bekleme.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">emoji_events</span>
                <h3 class="font-bold mb-2">Backtest ve Optimizasyon</h3>
                <p class="text-xs text-on-surface-variant">Kurduğunuz stratejinin geçmiş verilerdeki başarısını ölçme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 2 AND DersNo = 12;
