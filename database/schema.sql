CREATE DATABASE IF NOT EXISTS g32_karzarar
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE g32_karzarar;

CREATE TABLE IF NOT EXISTS Urunler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Tarih DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Ad VARCHAR(120) NOT NULL,
    Aciklama VARCHAR(30) NOT NULL,
    StokAdedi INT NOT NULL,
    AlisFiyati DECIMAL(18,2) NOT NULL,
    SatisFiyati DECIMAL(18,2) NOT NULL,
    BirimKarZarar DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    StokDegeri DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    INDEX idx_urunler_tarih (Tarih),
    INDEX idx_urunler_ad_tarih (Ad, Tarih, Id)
);