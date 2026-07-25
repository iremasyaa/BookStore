/* * -----------------------------------------------------------------------------------------------------------------
 * YAZAR CONTROLLER - LİSTELEME, DETAY VE API ENTEGRASYONU
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projedeki yazarların yönetimini ve veri zenginleştirmesini yaptığım bölümdür.
 * Burada 3 kritik işlem gerçekleştiriyorum:
 * * 1. DÜZENLİ LİSTELEME: Kullanıcı deneyimi için yazarları veritabanından rastgele değil, 
 * isim sırasına (A-Z) göre sıralayarak listeliyorum.
 * * 2. İLİŞKİSEL VERİ GÖSTERİMİ: Yazar detayına girildiğinde, sadece yazarın biyografisini değil,
 * o yazarın yazdığı tüm kitapları da ilişkili tablodan (Include) çekerek tek sayfada gösteriyorum.
 * * 3. DIŞ SERVİS ENTEGRASYONU: Yazarların fotoğraflarını tek tek elle arayıp yüklemek yerine,
 * Open Library isimli uluslararası kitap veritabanı servisine kod üzerinden bağlanıyorum.
 * Yazarın ismini gönderip, eğer fotoğrafı varsa otomatik olarak indirip veritabanıma kaydeden bir bot yazdım.
 *  Bazı yazarları bulamadığım veya eşleştiremediğim için sonradan gerekli resimleri img klasörüne ekledim.
 * -----------------------------------------------------------------------------------------------------------------
 */


using Kitapyurdu.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Kitapyurdu.Controllers
{
    public class YazarController : Controller
    {
        // Veritabanı bağlantısı 
        KitapyurduDbContext db = new KitapyurduDbContext();

        // 1. Tüm Yazarları Listeleme Metodu
        public IActionResult TumYazarlar()
        {
            // Veritabanındaki 'Yazarlar' tablosu kullanılıyor
            var yazarlar = db.Yazarlars.OrderBy(x => x.AdSoyad).ToList();
            return View(yazarlar);
        }

        // 2. Yazara tıklandığında çalışacak detay metodu
        public IActionResult Detay(int id)
        {
            var yazar = db.Yazarlars
                          .Include(y => y.Kitaplars)
                          .FirstOrDefault(y => y.YazarId == id);

            if (yazar == null)
            {
                return NotFound();
            }

            return View(yazar);
        }
        [HttpGet]
        public async Task<IActionResult> YazarFotograflariniGuncelle()
        {

            using (var context = new KitapyurduDbContext())
            {
                var yazarlar = context.Yazarlars.ToList();
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; KutuphaneBot/1.0)");

                    foreach (var yazar in yazarlar)
                    {
                        try
                        {
                            // Open Library üzerinden yazar ismine göre fotoğraf çekiyoruz
                            // "L" (Large) en iyi kaliteyi verir
                            string fotoUrl = $"https://covers.openlibrary.org/a/name/{Uri.EscapeDataString(yazar.AdSoyad)}-L.jpg?default=false";

                            // Resmin gerçekten var olup olmadığını kontrol et
                            var response = await client.GetAsync(fotoUrl);

                            if (response.IsSuccessStatusCode)
                            {
                                yazar.YazarResimYolu = fotoUrl;
                            }
                            else
                            {
                                // Resim bulunamazsa veritabanındaki yolu temizle veya varsayılan ikon yap
                                yazar.YazarResimYolu = "/img/yazarlar/default-yazar.png";
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                    context.SaveChanges();
                }
            }
            return Content("İşlem tamamlandı. Bulunabilen tüm yazar fotoğrafları Open Library üzerinden güncellendi.");
        }
    }
}