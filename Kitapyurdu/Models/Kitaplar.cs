/* * -----------------------------------------------------------------------------------------------------------------
 * KİTAPLAR MODELİ - MERKEZİ VARLIK (CORE ENTITY)
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, veritabanı tasarımımın "Kalbi" olarak konumlandırdım. Projedeki diğer tüm tablolar 
 * (Yazar, Yayınevi, Kategori, Sipariş, Yorum) bir şekilde bu tablo ile ilişkilidir.
 * Mimari kurgum şu şekildedir:
 * 
 * * 1. İLİŞKİSEL KAVŞAK NOKTASI: Bu tablo, Yazar, Yayınevi ve Kategori gibi "Ana Veri" (Master Data) tablolarını 
 * Yabancı Anahtarlar (Foreign Key) ile kendisine bağlar. Böylece veri tekrarını önleyerek 
 * veritabanı normalizasyon kurallarına (3NF) tam uyum sağladım.
 * 
 * * 2. HAREKET MERKEZİ: Kullanıcıların yaptığı tüm işlemler (Sepete atma, Favoriye ekleme, Satın alma, Yorum yapma)
 * bu tablo üzerinden döner. Bu yüzden 'ICollection' ile tanımladığım ilişkiler sayesinde, 
 * bir kitabın tüm tarihçesine (Kaç kere satıldı? Kimler yorum yaptı?) tek bir sorgu ile ulaşabiliyorum.
 * 
 * * 3. STOK VE VİTRİN YÖNETİMİ: Fiyat, Stok Adedi ve Resim Yolu gibi kritik verileri burada tutarak, 
 * e-ticaret süreçlerinin (Stok düşme, Fiyat güncelleme) ana yönetimini bu model üzerinden gerçekleştiriyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Kitaplar
{
    public int KitapId { get; set; }

    public string KitapAdi { get; set; } = null!;

    public int YazarId { get; set; }

    public int YayineviId { get; set; }

    public int KategoriId { get; set; }

    public int SayfaSayisi { get; set; }

    public decimal Fiyat { get; set; }

    public string? Ozet { get; set; }

    public int? StokAdedi { get; set; }

    public string? ResimYolu { get; set; }


    public DateTime? EklenmeTarihi { get; set; }

    public virtual ICollection<Favoriler> Favorilers { get; set; } = new List<Favoriler>();

    public virtual Kategoriler Kategori { get; set; } = null!;

    public virtual ICollection<Sepet> Sepets { get; set; } = new List<Sepet>();

    public virtual ICollection<SiparisDetaylari> SiparisDetaylaris { get; set; } = new List<SiparisDetaylari>();

    public virtual Yayinevleri Yayinevi { get; set; } = null!;

    public virtual Yazarlar Yazar { get; set; } = null!;

    public virtual ICollection<Yorumlar> Yorumlars { get; set; } = new List<Yorumlar>();
}
