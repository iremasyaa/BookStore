/* * -----------------------------------------------------------------------------------------------------------------
 * SEPET CONTROLLER - ALIŞVERİŞ SÜRECİ VE SİPARİŞ YÖNETİMİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projenin nakit akışını sağlayan son aşamayı, yani alışveriş döngüsünü yönetir.
 * Mimari olarak şu kritik süreçleri işliyorum:
 * 
 * * 1. SEPET MANTIĞI: Ürün eklerken basit bir ekleme yapmıyorum; önce sepeti kontrol ediyorum.
 * Ürün zaten varsa yeni satır eklemek yerine adedini artırarak veritabanı optimizasyonu sağlıyorum.
 * Ayrıca kullanıcıyı sayfalar arasında kaybetmemek için 'Referer' header'ı ile geldiği yere geri gönderiyorum.
 * 
 * * 2. SATIN ALMA: 'SatinAl' metodunda bütünleşik bir işlem (Transaction) yürütüyorum.
 * Sipariş oluşturulduğu anda; önce 'Sipariş Başlığı' (Master), sonra 'Sipariş Detayları' (Detail) 
 * veritabanına işleniyor ve işlem başarılıysa kullanıcının sepeti temizleniyor.
 * 
 * * 3. KULLANICI DENEYİMİ VE PROFİL GÜNCELLEME: Kullanıcı satın alma sırasında adres formunu doldurduğunda,
 * eğer profilinde kayıtlı bir adresi yoksa, bu veriyi otomatik olarak üye profiline de kaydederek
 * bir sonraki alışverişinde kolaylık sağlıyorum.
 * 
 * * 4. OTURUM SENKRONİZASYONU: Sepete yapılan her ekleme veya çıkarma işleminde, Session üzerindeki
 * sayaç verisini güncelleyerek, sitenin sağ üst köşesindeki sepet ikonunun her zaman doğru sayıyı göstermesini garantiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */


using Microsoft.AspNetCore.Mvc;
using Kitapyurdu.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System;

namespace Kitapyurdu.Controllers
{
    public class SepetController : Controller
    {
        // Veritabanı bağlantısı
        KitapyurduDbContext db = new KitapyurduDbContext();

        public IActionResult Index()
        {
            // Session'dan kullanıcı ID'sini alıyoruz
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciID");

            if (kullaniciId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Veritabanından bu kullanıcının sepetindeki ürünleri getiriyoruz
            var sepetim = db.Sepets
                .Include(s => s.Kitap) // Kitap bilgilerini de çekiyoruz
                .Where(s => s.KullaniciId == kullaniciId)
                .ToList();

            return View(sepetim);
        }

        public IActionResult Ekle(int kitapId)
        {
            // 1. Kullanıcı giriş yapmış mı kontrol et
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciID");

            if (kullaniciId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Bu kitap kullanıcının sepetinde zaten var mı?
            var sepetUrun = db.Sepets.FirstOrDefault(s => s.KullaniciId == kullaniciId && s.KitapId == kitapId);

            if (sepetUrun != null)
            {
                // Varsa adedini 1 artır
                sepetUrun.Adet++;
            }
            else
            {
                // Yoksa yeni bir sepet satırı oluştur
                var yeniSepet = new Sepet
                {
                    KullaniciId = (int)kullaniciId,
                    KitapId = kitapId,
                    Adet = 1
                };
                db.Sepets.Add(yeniSepet);
            }

            // 3. Değişiklikleri kaydet
            db.SaveChanges();

            // Sepet İkonundaki Sayıyı Güncelle
            SepetSayisiniGuncelle((int)kullaniciId);

            // 4. Kullanıcıyı geldiği sayfaya geri gönder
            string referer = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(referer))
            {
                return RedirectToAction("Index", "Home");
            }

            return Redirect(referer);
        }

        [HttpPost]
        public IActionResult AdetGuncelle(int sepetId, int adet)
        {
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciID");
            if (kullaniciId == null) return Unauthorized();

            var urun = db.Sepets.Find(sepetId);

            if (urun != null && urun.KullaniciId == kullaniciId)
            {
                urun.Adet = adet;
                db.SaveChanges();
                SepetSayisiniGuncelle((int)kullaniciId);
                return Ok();
            }

            return BadRequest();
        }

        public IActionResult Sil(int id)
        {
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciID");

            var urun = db.Sepets.Find(id);
            if (urun != null)
            {
                db.Sepets.Remove(urun);
                db.SaveChanges();

                if (kullaniciId != null)
                {
                    SepetSayisiniGuncelle((int)kullaniciId);
                }
            }
            return RedirectToAction("Index");
        }

        // =========================================================
        // SATIN ALMA İŞLEMLERİ
        // =========================================================

        [HttpGet]
        public IActionResult SatinAl()
        {
            // Giriş kontrolü
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciID");
            if (kullaniciId == null) return RedirectToAction("Login", "Account");

            // Sepeti kontrol et (Boşsa satın almaya giremez)
            var sepet = db.Sepets.Include(s => s.Kitap).Where(x => x.KullaniciId == kullaniciId).ToList();
            if (sepet.Count == 0) return RedirectToAction("Index");

            // Toplam tutarı hesapla
            decimal toplamTutar = sepet.Sum(x => (x.Kitap.Fiyat) * (x.Adet ?? 1));

            // Kargo firmalarını veritabanından çekip View'a gönderiyoruz
            ViewBag.Kargolar = db.KargoFirmalaris.ToList();

            // Toplam tutarı View'a gönder
            ViewBag.OdenecekTutar = toplamTutar;

            // Kullanıcının kayıtlı adresi varsa onu da gönderelim
            var kullanici = db.Kullanicilars.Find(kullaniciId);
            ViewBag.KayitliAdres = kullanici?.Adres;

            return View();
        }

        [HttpPost]
        public IActionResult SatinAl(string teslimatAdresi, int kargoId, string odemeTipi)
        {
            int? kullaniciId = HttpContext.Session.GetInt32("KullaniciID");
            if (kullaniciId == null) return RedirectToAction("Login", "Account");

            // 1. Sepetteki ürünleri getir
            var sepet = db.Sepets.Include(s => s.Kitap).Where(x => x.KullaniciId == kullaniciId).ToList();
            if (sepet.Count == 0) return RedirectToAction("Index");

            // -------------------------------------------------------------
            // YENİ EKLENEN KISIM: EKSİK PROFİL TAMAMLAMA
            // Kullanıcının adresi yoksa, buraya girdiği adresi profiline kaydet.
            // -------------------------------------------------------------
            var kullanici = db.Kullanicilars.Find(kullaniciId);
            if (kullanici != null)
            {
                if (string.IsNullOrEmpty(kullanici.Adres))
                {
                    kullanici.Adres = teslimatAdresi;
                    // Eğer telefon da formdan gelseydi: kullanici.Telefon = telefon;
                    db.SaveChanges(); // Profil güncellemesini kaydet
                }
            }
            // -------------------------------------------------------------

            // 2. Sipariş Başlığını Oluştur (Siparisler Tablosu)
            Siparisler yeniSiparis = new Siparisler();
            yeniSiparis.KullaniciId = (int)kullaniciId;
            yeniSiparis.Tarih = DateTime.Now;
            yeniSiparis.Durum = "Sipariş Alındı";
            yeniSiparis.TeslimatAdresi = teslimatAdresi;
            yeniSiparis.KargoId = kargoId;
            yeniSiparis.OdemeTipi = odemeTipi;

            // Toplam tutarı hesapla
            yeniSiparis.ToplamTutar = sepet.Sum(x => (x.Kitap.Fiyat) * (x.Adet ?? 1));

            db.Siparislers.Add(yeniSiparis);
            db.SaveChanges(); // Önce bunu kaydetmeliyiz ki SiparisId oluşsun

            // 3. Sipariş Detaylarını Oluştur (SiparisDetaylari Tablosu)
            foreach (var item in sepet)
            {
                SiparisDetaylari detay = new SiparisDetaylari();
                detay.SiparisId = yeniSiparis.SiparisId; // Oluşan ID'yi buraya veriyoruz
                detay.KitapId = item.KitapId;
                detay.Adet = item.Adet ?? 1;
                detay.BirimFiyat = item.Kitap.Fiyat; // Fiyatı o anki haliyle kaydediyoruz

                db.SiparisDetaylaris.Add(detay);
            }

            // 4. Sepeti Boşalt
            db.Sepets.RemoveRange(sepet);

            // Sepet ikonunu sıfırlamak için Session'ı güncelle
            HttpContext.Session.SetInt32("SepetAdet", 0);

            db.SaveChanges();

            // Başarılı sayfasına gönder
            return RedirectToAction("SiparisTamamlandi");
        }

        public IActionResult SiparisTamamlandi()
        {
            return View();
        }

        // --- YARDIMCI METOT ---
        private void SepetSayisiniGuncelle(int kullaniciId)
        {
            var toplamAdet = db.Sepets
                .Where(x => x.KullaniciId == kullaniciId)
                .Sum(x => x.Adet);

            HttpContext.Session.SetInt32("SepetAdet", (int)(toplamAdet ?? 0));
        }
    }
}