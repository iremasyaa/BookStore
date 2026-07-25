/* * -----------------------------------------------------------------------------------------------------------------
 * HOME CONTROLLER - ANASAYFA VE VÝTRÝN YÖNETÝMÝ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, son kullanýcýnýn siteye girdiði an karþýlaþtýðý vitrini ve içerik akýþýný yönetmektedir.
 * Temel iþleyiþ mantýðým þu þekildedir:
 * 
 * * 1. VÝTRÝN YÖNETÝMÝ (INDEX): Anasayfada kullanýcýya zengin bir içerik sunmak için 'AnasayfaViewModel' 
 * adýnda özel bir model tasarladým. Bu model sayesinde tek bir sorguda 'Yeni Gelenler', 'Çok Satanlar', 
 * 'Ayýn Yazarlarý' ve 'Popüler Yayýnevleri' gibi farklý veri setlerini ayný View'a taþýyabiliyorum.
 * 
 * * 2. KULLANICI ETKÝLEÞÝMÝ (ÞANSINI DENE): Kullanýcýlarýn site içinde daha fazla vakit geçirmesini saðlamak 
 * amacýyla geliþtirdiðim bu özellik, veritabanýndan rastgele bir kitap seçerek kullanýcýyý doðrudan 
 * o kitabýn detay sayfasýna yönlendiriyor.
 * 
 * * 3. VERÝ BAKIM VE ONARIM (RESÝMLERÝ TAMÝR ET): Geliþtirme aþamasýnda veritabanýndaki kitap kapak resimlerinin 
 * eksik veya hatalý olmasý durumunda çalýþan bir yardýmcý metottur. Kitap adlarýný ve yayýnevlerini analiz ederek, 
 * uygun dýþ kaynaklý (URL) görselleri otomatik olarak veritabanýna iþliyordu ve vitrinin her zaman dolu görünmesini amaçlamýþtým.
 * Yerli yazarlar ve yayýnevlerine visual studio kütüphanelerinde ulaþamadýðým ve bazý linklerin güvenlik protokolü gereði kýrýk olmasý 
 * nedeniyle olasý hata ihtimaline karþý tüm kitaplara ait resimleri img klasörüne ekledim.Bazý kitaplar url ile bazý kitaplar resimler 
 * ile sistemde görünüyor.
 * -----------------------------------------------------------------------------------------------------------------
 */


using Microsoft.AspNetCore.Mvc;
using Kitapyurdu.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Kitapyurdu.Controllers
{
    public class HomeController : Controller
    {

        KitapyurduDbContext db = new KitapyurduDbContext();

        public IActionResult Index()
        {
            try
            {
              
                AnasayfaViewModel model = new AnasayfaViewModel();

                model.YeniGelenler = db.Kitaplars.Include(k => k.Yazar).Include(k => k.Yayinevi).OrderByDescending(x => x.EklenmeTarihi).Take(10).ToList();

                model.CokSatanlar = db.Kitaplars.Include(k => k.Yazar).Include(k => k.Yayinevi).OrderBy(x => x.StokAdedi).Take(10).ToList();

                model.AyinYazarlari = db.Yazarlars.Take(10).ToList();
                model.AyinYayinevleri = db.Yayinevleris.Take(10).ToList();
                model.Kategoriler = db.Kategorilers.ToList();

                return View(model);
            }
            catch (Exception ex)
            {

                return Content("Hata oluþtu: " + ex.Message);
            }
        }
        public IActionResult SansiniDene()
        {
            var idler = db.Kitaplars.Select(k => k.KitapId).ToList();

            if (idler.Count > 0)
            {
                Random rnd = new Random();
                int id = idler[rnd.Next(idler.Count)];

                return RedirectToAction("Detay", "Kitap", new { id = id });
            }
            return RedirectToAction("Index");
        }
        public IActionResult ResimleriTamirEt()
        {
            var kitaplar = db.Kitaplars.Include(k => k.Yayinevi).ToList();
            int sayac = 0;

            foreach (var k in kitaplar)
            {
                string ad = k.KitapAdi.ToLower().Trim();
                string yayinevi = k.Yayinevi != null ? k.Yayinevi.YayineviAdi.ToLower() : "";
                string yeniResim = "";

                if (yayinevi.Contains("iþ bankasý") || yayinevi.Contains("is bankasi"))
                {
                    if (ad.Contains("sefiller")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064052_1.jpg";
                    else if (ad.Contains("suç ve ceza")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064104_1.jpg";
                    else if (ad.Contains("vadideki zambak")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/000000066495_1.jpg";
                    else if (ad.Contains("anna karenina")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064552_1.jpg";
                    else if (ad.Contains("karamazov")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064556_1.jpg";
                    else if (ad.Contains("devlet")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064560_1.jpg";
                    else if (ad.Contains("böyle buyurdu")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001950732001_1.jpg";
                    else if (ad.Contains("sokratesin savunmasý")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000222955_1.jpg";
                    else if (ad.Contains("satranç")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000562120_1.jpg";
                    else if (ad.Contains("dönüþüm")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000589886_1.jpg";
                    else if (ad.Contains("alice")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064562_1.jpg";
                    else if (ad.Contains("denemeler")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064558_1.jpg";
                    else if (ad.Contains("bize göre")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000690013_1.jpg";
                    else if (ad.Contains("nutuk")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064585_1.jpg";
                    else if (ad.Contains("olaðanüstü bir gece")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000660600_1.jpg";
                }
                else if (yayinevi.Contains("yapý kredi") || yayinevi.Contains("yky"))
                {
                    if (ad.Contains("kürk mantolu")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000058245_1.jpg";
                    else if (ad.Contains("içimizdeki þeytan")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000061299_1.jpg";
                    else if (ad.Contains("kuyucaklý yusuf")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000058238_1.jpg";
                    else if (ad.Contains("harry potter") && ad.Contains("felsefe")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000105599_1.jpg";
                    else if (ad.Contains("harry potter") && ad.Contains("sýrlar")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000105600_1.jpg";
                    else if (ad.Contains("semerkant")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000057262_1.jpg";
                    else if (ad.Contains("sevda sözleri")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000058229_1.jpg";
                    else if (ad.Contains("sakarya türküsü")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000063683_1.jpg";
                    else if (ad.Contains("masumiyet müzesi")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000363293_1.jpg";
                    else if (ad.Contains("beyoðlu rapsodisi")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000187847_1.jpg";
                    else if (ad.Contains("henüz vakit varken")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000251755_1.jpg";
                    else if (ad.Contains("kýrmýzý saçlý kadýn")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000684662_1.jpg";
                }
                else if (yayinevi.Contains("can yayýnlarý") || yayinevi.Contains("can yay"))
                {
                    if (ad.Contains("1984")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064038_1.jpg";
                    else if (ad.Contains("hayvan çiftliði")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064039_1.jpg";
                    else if (ad.Contains("þeker portakalý")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064031_1.jpg";
                    else if (ad.Contains("simyacý")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000064114_1.jpg";
                    else if (ad.Contains("iki þehrin hikayesi")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001921935001_1.jpg";
                    else if (ad.Contains("küçük prens")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000636281_1.jpg";
                    else if (ad.Contains("tutunamayanlar")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000061274_1.jpg";
                    else if (ad.Contains("serenad")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000362319_1.jpg";
                }
                else if (yayinevi.Contains("altýn kitaplar"))
                {
                    if (ad.Contains("o (it)")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001831872001_1.jpg";
                    else if (ad.Contains("medyum")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000052309_1.jpg";
                    else if (ad.Contains("hayvan mezarlýðý")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001890859001_1.jpg";
                    else if (ad.Contains("sadist")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000063251_1.jpg";
                    else if (ad.Contains("doðu ekspresinde")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000330686_1.jpg";
                    else if (ad.Contains("on küçük zenci")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001859609001_1.jpg";
                }
                else if (yayinevi.Contains("ithaki"))
                {
                    if (ad.Contains("dune")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001888497001_1.jpg";
                    else if (ad.Contains("fahrenheit")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001794273001_1.jpg";
                    else if (ad.Contains("cesur yeni dünya")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000066848_1.jpg";
                    else if (ad.Contains("vakýf")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001798544001_1.jpg";
                    else if (ad.Contains("zaman makinesi")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001784659001_1.jpg";
                }
                else if (yayinevi.Contains("inkýlap"))
                {
                    if (ad.Contains("çalýkuþu")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000066270_1.jpg";
                }
                else if (yayinevi.Contains("dergah"))
                {
                    if (ad.Contains("saatleri ayarlama")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000065438_1.jpg";
                }
                else if (yayinevi.Contains("metis"))
                {
                    if (ad.Contains("yüzüklerin efendisi")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000091398_1.jpg";
                }
                else if (yayinevi.Contains("pegasus"))
                {
                    if (ad.Contains("atomik")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001865987001_1.jpg";
                    else if (ad.Contains("momo")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001793739001_1.jpg";
                }
                else if (yayinevi.Contains("kronik"))
                {
                    if (ad.Contains("bir ömür")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0001801899001_1.jpg";
                }
                else if (yayinevi.Contains("domingo"))
                {
                    if (ad.Contains("elon musk")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0002011116001_1.jpg";
                    else if (ad.Contains("steve jobs")) yeniResim = "https://i.dr.com.tr/cache/600x600/0/0000000371078_1.jpg";
                }

                if (!string.IsNullOrEmpty(yeniResim))
                {
                    k.ResimYolu = yeniResim;
                    sayac++;
                }
                else if (string.IsNullOrEmpty(k.ResimYolu) || !k.ResimYolu.StartsWith("http"))
                {
                    k.ResimYolu = "https://upload.wikimedia.org/wikipedia/commons/1/14/No_Image_Available.jpg";
                }
            }

            db.SaveChanges();
            return Content($"MÜKEMMEL! Tam {sayac} adet kitabýn kapaðý güncellendi.");
        }
    }

    public class KitapVerisi
    {
        public string Cat { get; set; } 
        public string Title { get; set; }   
        public string Author { get; set; }  
        public string Pub { get; set; }     
        public double Price { get; set; } 
        public string Ozet { get; set; }   
        public string Img { get; set; }   
    }
}