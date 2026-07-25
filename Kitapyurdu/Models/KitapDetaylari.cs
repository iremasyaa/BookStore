/* * -----------------------------------------------------------------------------------------------------------------
 * KİTAP DETAYLARI MODELİ - VERİ AGREGASYONU VE RAPORLAMA (VIEW MODEL)
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, veritabanındaki parçalı verileri (Kitap, Yazar, Kategori, Yayınevi) tek bir düzlemde
 * birleştirmek için tasarladım. Bu modelin mimari amacı şudur:
 * 
 * * 1. PERFORMANS OPTİMİZASYONU: Arayüzde (UI) bir kitap listesi gösterirken her satır için tekrar tekrar
 * veritabanında JOIN işlemi yapmamak adına, bu modeli veritabanındaki hazır bir 'View' yapısına 
 * veya birleştirilmiş sorgu sonucuna karşılık gelecek şekilde hazırladım.
 * 
 * * 2. VERİ DÜZLEŞTİRME: Normalde ilişkisel tablolarda (Örn: Kitap.Yazar.AdSoyad) şeklinde
 * erişilen verileri, burada doğrudan 'YazarAdi' gibi özelliklere taşıyarak veriye erişimi hızlandırdım 
 * ve karmaşıklığı azalttım.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class KitapDetaylari
{
    public int KitapId { get; set; }

    public string KitapAdi { get; set; } = null!;

    public decimal Fiyat { get; set; }

    public string? ResimYolu { get; set; }

    public string? Ozet { get; set; }

    public int SayfaSayisi { get; set; }

    public int KategoriId { get; set; }

    public int YazarId { get; set; }

    public int YayineviId { get; set; }

    public string? StokDurumu { get; set; }

    public decimal? OrtalamaPuan { get; set; }

    public string YazarAdi { get; set; } = null!;

    public string YayineviAdi { get; set; } = null!;

    public string KategoriAdi { get; set; } = null!;
}
