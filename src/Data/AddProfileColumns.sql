-- ═══════════════════════════════════════════════════════════════════════
-- KullaniciBilgileri Tablosu - Profil Ayarları Sütunları Ekleme
-- Tarih: 2026-04-04
-- Açıklama: Profil Ayarları sayfası için gerekli yeni sütunları ekler.
-- NOT: Bu script idempotent'tir (tekrar çalıştırılabilir).
-- ═══════════════════════════════════════════════════════════════════════

-- PhoneNumber sütunu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'KullaniciBilgileri' AND COLUMN_NAME = 'PhoneNumber')
BEGIN
    ALTER TABLE KullaniciBilgileri ADD PhoneNumber NVARCHAR(20) NULL;
    PRINT 'PhoneNumber sütunu eklendi.';
END
GO

-- DateOfBirth sütunu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'KullaniciBilgileri' AND COLUMN_NAME = 'DateOfBirth')
BEGIN
    ALTER TABLE KullaniciBilgileri ADD DateOfBirth DATE NULL;
    PRINT 'DateOfBirth sütunu eklendi.';
END
GO

-- EducationLevel sütunu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'KullaniciBilgileri' AND COLUMN_NAME = 'EducationLevel')
BEGIN
    ALTER TABLE KullaniciBilgileri ADD EducationLevel NVARCHAR(50) NULL;
    PRINT 'EducationLevel sütunu eklendi.';
END
GO

-- Occupation sütunu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'KullaniciBilgileri' AND COLUMN_NAME = 'Occupation')
BEGIN
    ALTER TABLE KullaniciBilgileri ADD Occupation NVARCHAR(100) NULL;
    PRINT 'Occupation sütunu eklendi.';
END
GO

-- City sütunu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'KullaniciBilgileri' AND COLUMN_NAME = 'City')
BEGIN
    ALTER TABLE KullaniciBilgileri ADD City NVARCHAR(100) NULL;
    PRINT 'City sütunu eklendi.';
END
GO

-- AboutMe sütunu
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'KullaniciBilgileri' AND COLUMN_NAME = 'AboutMe')
BEGIN
    ALTER TABLE KullaniciBilgileri ADD AboutMe NVARCHAR(500) NULL;
    PRINT 'AboutMe sütunu eklendi.';
END
GO

PRINT '✅ Tüm profil sütunları başarıyla kontrol edildi/eklendi.';
GO
