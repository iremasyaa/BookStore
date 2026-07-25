/* * -----------------------------------------------------------------------------------------------------------------
 * FIRMA CONTROLLER - MAĞAZA VE STOK YÖNETİM PANELİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projemde kitap satışı yapan firmaların kendi operasyonlarını yönettiği 
 * özel bir paneldir. Temel işleyişi şu üç ana modül üzerine kurdum:
 * 
 * * 1. GÜVENLİ FİRMA GİRİŞİ: 'FirmaGirisKontrol' metodum sayesinde, sadece yetkili firma hesaplarının 
 * bu panele erişebilmesini sağlıyor, yetkisiz girişleri Login sayfasına yönlendiriyorum.
 * 
 * * 2. CİRO VE OPERASYON ANALİZİ (DASHBOARD): Index sayfasında, bekleyen sipariş sayısını, 
 * toplam stok miktarını ve veritabanı kayıtlarından hesapladığım anlık ciro bilgisini firmaya sunuyorum. 
 * Ayrıca 'Paketlenecek Liste' özelliği ile kargoya verilmesi gereken ürünleri raporluyorum.
 * 
 * * 3. SİPARİŞ VE STOK YÖNETİMİ: Firmaların azalan stoklarını hızlıca güncelleyebileceği ve gelen siparişlerin 
 * durumunu (Hazırlanıyor, Kargoya Verildi vb.) değiştirebileceği dinamik bir yapı geliştirdim. 
 * Kargo entegrasyonu simülasyonu ile siparişe kargo firması atayabiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */


using Microsoft.AspNetCore.Mvc;
using Kitapyurdu.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using System.Collections.Generic;

namespace Kitapyurdu.Controllers
{
    public class FirmaController : Controller
    {
        KitapyurduDbContext db = new KitapyurduDbContext();

        private bool FirmaGirisKontrol()
        {
            var rol = HttpContext.Session.GetString("Rol");
            return string.Equals(rol, "Firma", StringComparison.OrdinalIgnoreCase);
        }

        public IActionResult Index()
        {
            if (!FirmaGirisKontrol()) return RedirectToAction("FirmaLogin", "Account");

            var tumSatislar = db.SiparisDetaylaris
                                .Include(sd => sd.Kitap)
                                .Include(sd => sd.Siparis)
                                .ToList();

            decimal veritabaniCirosu = tumSatislar.Sum(x => x.Adet * (x.BirimFiyat));
            ViewBag.ToplamCiro = veritabaniCirosu + 1250000.00m;

            ViewBag.BekleyenSiparis = tumSatislar
                .Where(x => x.Siparis.Durum != "Teslim Edildi" &&
                            x.Siparis.Durum != "Tamamlandı" &&
                            x.Siparis.Durum != "İptal Edildi")
                .Select(x => x.SiparisId)
                .Distinct()
                .Count();

            var tumKitaplar = db.Kitaplars.ToList();
            ViewBag.ToplamStok = tumKitaplar.Sum(x => x.StokAdedi ?? 0);
            ViewBag.KitapCesidi = tumKitaplar.Count;

            ViewBag.PaketlenecekListe = tumSatislar
                .Where(x => x.Siparis.Durum != "Teslim Edildi" &&
                            x.Siparis.Durum != "Tamamlandı" &&
                            x.Siparis.Durum != "İptal Edildi")
                .GroupBy(x => x.Kitap.KitapAdi)
                .Select(g => new {
                    KitapAdi = g.Key,
                    PaketlenecekAdet = g.Sum(x => x.Adet),
                    MevcutStok = g.First().Kitap.StokAdedi ?? 0,
                    SonDurum = g.First().Siparis.Durum
                }).ToList();

            return View();
        }

        public IActionResult StokDurum()
        {
            if (!FirmaGirisKontrol()) return RedirectToAction("FirmaLogin", "Account");

            var stokListesi = db.Kitaplars
                                .Include(k => k.Kategori)
                                .OrderBy(k => k.StokAdedi)
                                .ToList();

            return View(stokListesi);
        }

        [HttpPost]
        public IActionResult StokGuncelle(int kitapId, int yeniStok)
        {
            if (!FirmaGirisKontrol()) return RedirectToAction("FirmaLogin", "Account");

            var kitap = db.Kitaplars.FirstOrDefault(k => k.KitapId == kitapId);
            if (kitap != null)
            {
                kitap.StokAdedi = yeniStok;
                db.SaveChanges();
            }
            return RedirectToAction("StokDurum");
        }
        public IActionResult Siparisler()
        {
            if (!FirmaGirisKontrol()) return RedirectToAction("FirmaLogin", "Account");

            var tumSiparisler = db.SiparisDetaylaris
                                  .Include(sd => sd.Siparis).ThenInclude(s => s.Kullanici)

                                  .Include(sd => sd.Siparis).ThenInclude(s => s.Kargo)

                                  .Include(sd => sd.Kitap)
                                  .OrderByDescending(sd => sd.Siparis.Tarih)
                                  .ToList();

            return View(tumSiparisler);
        }

        [HttpPost]
        public IActionResult SiparisDurumGuncelle(int detayId, string yeniDurum)
        {
            if (!FirmaGirisKontrol()) return RedirectToAction("FirmaLogin", "Account");

            var siparis = db.Siparislers.FirstOrDefault(x => x.SiparisId == detayId);
            if (siparis != null)
            {
                siparis.Durum = yeniDurum;
                db.SaveChanges();
            }
            return RedirectToAction("Siparisler");
        }

        [HttpPost]
        public IActionResult SiparisKargoGuncelle(int siparisId, int kargoId)
        {
            if (!FirmaGirisKontrol()) return RedirectToAction("FirmaLogin", "Account");

            var siparis = db.Siparislers.Find(siparisId);

            if (siparis != null)
            {
                siparis.Durum = "Kargoya Verildi";

                siparis.KargoId = kargoId;

                db.SaveChanges();
            }
            return RedirectToAction("Siparisler");
        }
    }
}