/* * -----------------------------------------------------------------------------------------------------------------
 * KITAP CONTROLLER - ÜRÜN LİSTELEME VE DETAY YÖNETİMİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projenin en yoğun çalışan bölümüdür. Kitapları listelerken ve detaylarını gösterirken
 * performanslı ve güvenli bir yapı kurmak için şu 4 temel adımı izledim:
 * 
 * * 1. PERFORMANSLI FİLTRELEME: Veritabanını yormamak için Kategori, Yazar, Yayınevi ve Arama filtrelerini
 * tek tek sormak yerine, hepsini birleştirip tek bir seferde çekiyorum. Böylece gereksiz veri trafiğini engelliyorum.
 * 
 * * 2. İLİŞKİLİ VERİLERİ TEK SEFERDE ALMA: Kitap listesini çekerken, o kitaba ait Yazar ve Yayınevi bilgilerini de 
 * aynı anda (Include) getiriyorum. Bu sayede sayfa çok daha hızlı yükleniyor.
 * 
 * * 3. SQL FONKSİYONU KULLANIMI: Stok durumunun (Tükendi/Var) hesaplanmasını kod tarafında değil, 
 * veritabanına yazdığım özel bir fonksiyonla (fn_StokDurum) doğrudan SQL tarafında yaptırıyorum.
 * 
 * * 4. GÜVENLİK VE KURALLAR: 
 * - Yorumlar: Yazılan yorumları yönetici onaylayana kadar sitede gizli tutuyorum.
 * - Satın Alma Kontrolü: Bir kullanıcının yorum yapabilmesi için o kitabı satın almış ve teslim almış olması şartını arıyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using Microsoft.AspNetCore.Mvc;
using Kitapyurdu.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Http; 
using System.Collections.Generic; 
using System; 

namespace Kitapyurdu.Controllers
{
    public class KitapController : Controller
    {
        KitapyurduDbContext db = new KitapyurduDbContext();

        public IActionResult TumKitaplar(int? kategoriId, int? yayineviId, int? yazarId, string aranacakKelime, string siralama)
        {
            var sorgu = db.Kitaplars
                .Include(k => k.Yazar)
                .Include(k => k.Yayinevi)
                .Include(k => k.Kategori)
                .AsQueryable();

            if (kategoriId != null)
            {
                sorgu = sorgu.Where(k => k.KategoriId == kategoriId);
                ViewBag.FiltreBaslik = db.Kategorilers.Find(kategoriId)?.KategoriAdi;
            }

            if (yayineviId != null)
            {
                sorgu = sorgu.Where(k => k.YayineviId == yayineviId);
                string yayineviAdi = db.Yayinevleris.Find(yayineviId)?.YayineviAdi;
                ViewBag.FiltreBaslik = ViewBag.FiltreBaslik != null ? $"{ViewBag.FiltreBaslik} - {yayineviAdi}" : yayineviAdi;
            }

            if (yazarId != null)
            {
                sorgu = sorgu.Where(k => k.YazarId == yazarId);
                string yazarAdi = db.Yazarlars.Find(yazarId)?.AdSoyad;
                ViewBag.FiltreBaslik = ViewBag.FiltreBaslik != null ? $"{ViewBag.FiltreBaslik} - {yazarAdi}" : yazarAdi;
            }


            if (!string.IsNullOrEmpty(aranacakKelime))
            {
                sorgu = sorgu.Where(k => k.KitapAdi.Contains(aranacakKelime) ||
                                         k.Yazar.AdSoyad.Contains(aranacakKelime) ||
                                         k.Yayinevi.YayineviAdi.Contains(aranacakKelime));

                ViewBag.FiltreBaslik = $"'{aranacakKelime}' İçin Arama Sonuçları";
            }

            bool limitUygula = false;

            switch (siralama)
            {
                case "fiyat_artan":
                    sorgu = sorgu.OrderBy(k => k.Fiyat);
                    break;
                case "fiyat_azalan":
                    sorgu = sorgu.OrderByDescending(k => k.Fiyat);
                    break;
                case "isim_az":
                    sorgu = sorgu.OrderBy(k => k.KitapAdi);
                    break;
                case "isim_za":
                    sorgu = sorgu.OrderByDescending(k => k.KitapAdi);
                    break;
                case "yeni":
                    sorgu = sorgu.OrderByDescending(k => k.EklenmeTarihi);
                    limitUygula = true;
                    ViewBag.FiltreBaslik = "Yeni Çıkanlar";
                    break;
                case "coksatan":
                    sorgu = sorgu.OrderByDescending(k => k.StokAdedi);
                    limitUygula = true;
                    ViewBag.FiltreBaslik = "Çok Satanlar";
                    break;
                default:
                    sorgu = sorgu.OrderBy(k => k.KitapId);
                    break;
            }

            if (limitUygula)
            {
                sorgu = sorgu.Take(10);
                ViewBag.LimitUyarisi = "(Sadece İlk 10 Ürün Listeleniyor)";
            }

            if (ViewBag.FiltreBaslik == null) ViewBag.FiltreBaslik = "Tüm Kitaplar";


            ViewBag.Kategoriler = db.Kategorilers.OrderBy(x => x.KategoriAdi).ToList();
            ViewBag.Yazarlar = db.Yazarlars.OrderBy(x => x.AdSoyad).ToList();
            ViewBag.Yayinevleri = db.Yayinevleris.Where(x => x.Kitaplars.Any()).OrderBy(x => x.YayineviAdi).ToList();

            ViewBag.SeciliKategori = kategoriId;
            ViewBag.SeciliYazar = yazarId;
            ViewBag.SeciliYayinevi = yayineviId;
            ViewBag.SeciliSiralama = siralama;

            var kullaniciId = HttpContext.Session.GetInt32("KullaniciID");
            List<int> favoriKitapIdleri = new List<int>();

            if (kullaniciId != null)
            {
                favoriKitapIdleri = db.Favorilers.Where(x => x.KullaniciId == kullaniciId).Select(x => x.KitapId).ToList();
            }
            ViewBag.FavoriListesi = favoriKitapIdleri;

            return View(sorgu.ToList());
        }

        public IActionResult Detay(int id)
        {
  
            var kitap = db.Kitaplars
                          .Include(k => k.Yazar).Include(k => k.Yayinevi).Include(k => k.Kategori)
                          .Include(k => k.Yorumlars.Where(y => y.OnayDurumu == true)).ThenInclude(y => y.Kullanici)
                          .FirstOrDefault(x => x.KitapId == id);

            if (kitap == null) return RedirectToAction("TumKitaplar");

            ViewBag.StokDurumMetni = db.Database
                .SqlQueryRaw<string>("SELECT dbo.fn_StokDurum({0})", kitap.StokAdedi)
                .AsEnumerable().FirstOrDefault();

            var kullaniciId = HttpContext.Session.GetInt32("KullaniciID");
            var rol = HttpContext.Session.GetString("Rol");
            bool satinAldiMi = false;

 
            if (kullaniciId != null && rol == "Uye")
            {
                satinAldiMi = db.SiparisDetaylaris.Any(sd =>
                    sd.KitapId == id &&
                    sd.Siparis.KullaniciId == kullaniciId &&
                    sd.Siparis.Durum == "Teslim Edildi");
            }
            ViewBag.SatinAldiMi = satinAldiMi;

            bool yorumYaptiMi = false;
            if (kullaniciId != null)
            {
                yorumYaptiMi = db.Yorumlars.Any(y => y.KitapId == id && y.KullaniciId == kullaniciId);
            }
            ViewBag.YorumYaptiMi = yorumYaptiMi;

            var benzerKitaplar = db.Kitaplars.Where(x => x.KategoriId == kitap.KategoriId && x.KitapId != id).Take(10).ToList();
            ViewBag.BenzerKitaplar = benzerKitaplar;

            return View(kitap);
        }

        [HttpPost]
        public IActionResult YorumEkle(int KitapId, int Puan, string YorumMetni)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciID");
            if (kullaniciId == null) return RedirectToAction("Login", "Account");

            
            bool zatenYorumVarmi = db.Yorumlars.Any(y => y.KitapId == KitapId && y.KullaniciId == kullaniciId);
            if (zatenYorumVarmi) return RedirectToAction("Detay", new { id = KitapId });

            Yorumlar yeniYorum = new Yorumlar()
            {
                KitapId = KitapId,
                KullaniciId = (int)kullaniciId,
                Puan = Puan,
                YorumMetni = YorumMetni,
                Tarih = DateTime.Now,
                OnayDurumu = false 
            };

            db.Yorumlars.Add(yeniYorum);
            db.SaveChanges();

            return RedirectToAction("Detay", new { id = KitapId });
        }

        public IActionResult Index()
        {
            return RedirectToAction("TumKitaplar");
        }
    }
}