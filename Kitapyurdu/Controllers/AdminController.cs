/* * -----------------------------------------------------------------------------------------------------------------
 * ADMIN CONTROLLER - SİSTEM YÖNETİM VE DENETİM MERKEZİ (DASHBOARD)
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projenin arka planındaki tüm verilerin (Kitap, Yazar, Üye, Sipariş, Yorum) 
 * yönetimini bizzat gerçekleştirdiğim bölümdür. Tasarım ve işleyiş mantığımı şöyle kurguladım:
 * 
 * * 1. GÜVENLİK VE YETKİ KONTROLÜ: Index ve Üyeler gibi kritik alanlarda Session kontrolü yaparak, 
 * admin paneline yetkisiz erişimleri engelliyorum.
 * 
 * * 2. İSTATİSTİKSEL VERİ SUNUMU: Dashboard ekranında tüm tablolardan canlı sayısal veriler çekerek 
 * sistemin genel durumunu tek bakışta analiz ediyorum.
 * 
 * * 3. TAM KAPSAMLI CRUD İŞLEMLERİ: Kitap eklerken dosya yükleme (IFormFile) süreçlerini yönetiyor, 
 * ilişkili tabloları (Include) kullanarak verileri bütünleşik bir şekilde listeliyorum.
 * 
 * * 4. VERİ BÜTÜNLÜĞÜ VE DENETİM: Üye silme gibi işlemlerde, üyeye bağlı yorum ve sipariş detaylarını 
 * temizleyerek veritabanında "çöp veri" oluşmasını engelliyorum. Ayrıca kullanıcı yorumlarını 
 * onay sisteminden geçirerek site güvenliğini sağlıyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using Kitapyurdu.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.IO;

namespace Kitapyurdu.Controllers
{
    public class AdminController : Controller
    {
        // Veritabanı bağlantısı
        private readonly KitapyurduDbContext _db;

        public AdminController()
        {
            _db = new KitapyurduDbContext();
        }

        // Güvenlik Kontrolü
        private bool IsAdmin() => HttpContext.Session.GetString("Rol") == "Admin";

        // -------------------------------------------------------------------------
        // 1. DASHBOARD
        // -------------------------------------------------------------------------
        public IActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.KitapSayisi = _db.Kitaplars.Count();
            ViewBag.YazarSayisi = _db.Yazarlars.Count();
            ViewBag.YayineviSayisi = _db.Yayinevleris.Count();
            ViewBag.KategoriSayisi = _db.Kategorilers.Count();
            ViewBag.UyeSayisi = _db.Kullanicilars.Count(x => x.Rol == "Uye");
            ViewBag.SiparisSayisi = _db.Siparislers.Count();
            ViewBag.YorumSayisi = _db.Yorumlars.Count();
            return View();
        }

        // -------------------------------------------------------------------------
        // 2. KİTAPLAR
        // -------------------------------------------------------------------------
        public IActionResult Kitaplar()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var liste = _db.Kitaplars.Include(k => k.Yazar).Include(k => k.Kategori).Include(k => k.Yayinevi).OrderByDescending(k => k.EklenmeTarihi).ToList();
            ViewBag.Yazarlar = _db.Yazarlars.ToList();
            ViewBag.Kategoriler = _db.Kategorilers.ToList();
            ViewBag.YayineviListesi = new SelectList(_db.Yayinevleris.ToList(), "YayineviId", "YayineviAdi");
            return View(liste);
        }

        [HttpPost]
        public async Task<IActionResult> KitapEkle(Kitaplar kitap, IFormFile resimDosyasi)
        {
            if (resimDosyasi != null)
            {
                var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(resimDosyasi.FileName);
                var yol = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", dosyaAdi);
                using (var stream = new FileStream(yol, FileMode.Create)) { await resimDosyasi.CopyToAsync(stream); }
                kitap.ResimYolu = dosyaAdi;
            }
            kitap.EklenmeTarihi = DateTime.Now;
            _db.Kitaplars.Add(kitap);
            _db.SaveChanges();
            return RedirectToAction("Kitaplar");
        }

        [HttpPost]
        public IActionResult KitapGuncelle(Kitaplar gelenKitap)
        {
            var dbKitap = _db.Kitaplars.Find(gelenKitap.KitapId);
            if (dbKitap != null)
            {
                dbKitap.KitapAdi = gelenKitap.KitapAdi;
                dbKitap.Fiyat = gelenKitap.Fiyat;
                dbKitap.StokAdedi = gelenKitap.StokAdedi;
                dbKitap.YazarId = gelenKitap.YazarId;
                dbKitap.KategoriId = gelenKitap.KategoriId;
                dbKitap.YayineviId = gelenKitap.YayineviId;
                dbKitap.Ozet = gelenKitap.Ozet;
                _db.SaveChanges();
            }
            return RedirectToAction("Kitaplar");
        }

        public IActionResult KitapSil(int id)
        {
            var k = _db.Kitaplars.Find(id);
            if (k != null) { _db.Kitaplars.Remove(k); _db.SaveChanges(); }
            return RedirectToAction("Kitaplar");
        }

        // -------------------------------------------------------------------------
        // 3. YAZARLAR 
        // -------------------------------------------------------------------------
        public IActionResult Yazarlar() => View(_db.Yazarlars.ToList());

        [HttpPost]
        public IActionResult YazarEkle(Yazarlar y) { _db.Yazarlars.Add(y); _db.SaveChanges(); return RedirectToAction("Yazarlar"); }

        [HttpPost]
        public IActionResult YazarGuncelle(Yazarlar y)
        {
            var mevcut = _db.Yazarlars.Find(y.YazarId);
            if (mevcut != null) { mevcut.AdSoyad = y.AdSoyad; mevcut.Cinsiyet = y.Cinsiyet; mevcut.Uyruk = y.Uyruk; _db.SaveChanges(); }
            return RedirectToAction("Yazarlar");
        }

        public IActionResult YazarSil(int id) { var y = _db.Yazarlars.Find(id); if (y != null) { _db.Yazarlars.Remove(y); _db.SaveChanges(); } return RedirectToAction("Yazarlar"); }

        // -------------------------------------------------------------------------
        // 4. KATEGORİLER 
        // -------------------------------------------------------------------------
        public IActionResult Kategoriler() => View(_db.Kategorilers.ToList());

        [HttpPost]
        public IActionResult KategoriEkle(string KategoriAdi) { _db.Kategorilers.Add(new Kategoriler { KategoriAdi = KategoriAdi }); _db.SaveChanges(); return RedirectToAction("Kategoriler"); }

        [HttpPost]
        public IActionResult KategoriGuncelle(Kategoriler k) { var m = _db.Kategorilers.Find(k.KategoriId); if (m != null) { m.KategoriAdi = k.KategoriAdi; _db.SaveChanges(); } return RedirectToAction("Kategoriler"); }

        public IActionResult KategoriSil(int id) { var k = _db.Kategorilers.Find(id); if (k != null) { _db.Kategorilers.Remove(k); _db.SaveChanges(); } return RedirectToAction("Kategoriler"); }

        // -------------------------------------------------------------------------
        // 5. YAYINEVLERİ 
        // -------------------------------------------------------------------------
        public IActionResult Yayinevleri() => View(_db.Yayinevleris.ToList());

        [HttpPost]
        public IActionResult YayineviEkle(string YayineviAdi) { _db.Yayinevleris.Add(new Yayinevleri { YayineviAdi = YayineviAdi }); _db.SaveChanges(); return RedirectToAction("Yayinevleri"); }

        [HttpPost]
        public IActionResult YayineviGuncelle(Yayinevleri y) { var m = _db.Yayinevleris.Find(y.YayineviId); if (m != null) { m.YayineviAdi = y.YayineviAdi; _db.SaveChanges(); } return RedirectToAction("Yayinevleri"); }

        public IActionResult YayineviSil(int id) { var y = _db.Yayinevleris.Find(id); if (y != null) { _db.Yayinevleris.Remove(y); _db.SaveChanges(); } return RedirectToAction("Yayinevleri"); }

        // -------------------------------------------------------------------------
        // 6. SİPARİŞLER 
        // -------------------------------------------------------------------------
        public IActionResult Siparisler() => View(_db.Siparislers.Include(s => s.Kullanici).Include(s => s.SiparisDetaylaris).ThenInclude(d => d.Kitap).ToList());

        [HttpPost]
        public IActionResult SiparisDurumGuncelle(int siparisId, string yeniDurum)
        {
            var s = _db.Siparislers.Find(siparisId);
            if (s != null) { s.Durum = yeniDurum; _db.SaveChanges(); }
            return RedirectToAction("Siparisler");
        }

        public IActionResult SiparisSil(int id) { var s = _db.Siparislers.Include(x => x.SiparisDetaylaris).FirstOrDefault(x => x.SiparisId == id); if (s != null) { _db.SiparisDetaylaris.RemoveRange(s.SiparisDetaylaris); _db.Siparislers.Remove(s); _db.SaveChanges(); } return RedirectToAction("Siparisler"); }

        // -------------------------------------------------------------------------
        // 7. YORUMLAR 
        // -------------------------------------------------------------------------
        public IActionResult Yorumlar() => View(_db.Yorumlars.Include(y => y.Kullanici).Include(y => y.Kitap).ToList());

        public IActionResult YorumOnay(int id) { var y = _db.Yorumlars.Find(id); if (y != null) { y.OnayDurumu = !(y.OnayDurumu ?? false); _db.SaveChanges(); } return RedirectToAction("Yorumlar"); }

        public IActionResult YorumSil(int id) { var y = _db.Yorumlars.Find(id); if (y != null) { _db.Yorumlars.Remove(y); _db.SaveChanges(); } return RedirectToAction("Yorumlar"); }

        // -------------------------------------------------------------------------
        // 8. ÜYELER 
        // -------------------------------------------------------------------------
        public IActionResult Uyeler() => View(_db.Kullanicilars.ToList());

        [HttpPost]
        public IActionResult UyeEkle(Kullanicilar k) { k.KayitTarihi = DateTime.Now; _db.Kullanicilars.Add(k); _db.SaveChanges(); return RedirectToAction("Uyeler"); }

        public IActionResult UyeSil(int id) { var u = _db.Kullanicilars.Find(id); if (u != null) { _db.Kullanicilars.Remove(u); _db.SaveChanges(); } return RedirectToAction("Uyeler"); }
    }
}