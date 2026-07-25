/* * -----------------------------------------------------------------------------------------------------------------
 * ANASAYFA VIEW MODEL - ÇOKLU VERİ TAŞIMA KATMANI
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıf, projenin veritabanı (Entity) katmanında bulunmayan, tamamen arayüz ihtiyacına yönelik
 * tasarladığım bir 'ViewModel'dir. Kullanım amacım şudur:
 * 
 * * 1. TEK MODEL KURALINI AŞMAK: MVC mimarisinde bir View sayfasına normalde sadece tek bir model gönderilebilir.
 * Ancak anasayfamda 'Yeni Çıkanlar', 'Çok Satanlar', 'Yazarlar' ve 'Kategoriler' gibi 
 * birbirinden farklı 5 ayrı tabloyu aynı anda göstermem gerekiyordu.
 * 
 * * 2. VERİ PAKETLEME: Tip güvenli olmayan yapılar kullanmak yerine,
 * tüm bu listeleri bu sınıfın içinde mülk (Property) olarak tanımladım. Böylece Controller tarafında verileri
 * bu kutunun içine doldurup, View tarafında tek bir nesne üzerinden hepsine erişebiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */


using System.Collections.Generic;

namespace Kitapyurdu.Models
{
    public class AnasayfaViewModel
    {
        public List<Kitaplar> YeniGelenler { get; set; }
        public List<Kitaplar> CokSatanlar { get; set; }
        public List<Yazarlar> AyinYazarlari { get; set; }
        public List<Yayinevleri> AyinYayinevleri { get; set; }
        public List<Kategoriler> Kategoriler { get; set; }
    }
}