/* * -----------------------------------------------------------------------------------------------------------------
 * KATEGORI CONTROLLER - İÇERİK NAVİGASYON VE SINIFLANDIRMA MERKEZİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projedeki kitapların kullanıcı tarafından kolayca keşfedilebilmesi için kurduğum 
 * navigasyon yapısını yönetir. Temel işleyiş mantığım şudur:
 * 
 * * 1. KULLANICI DOSTU LİSTELEME: Veritabanındaki tüm kategori başlıklarını ham haliyle değil, 
 * kullanıcıların aradığını rahat bulabilmesi için alfabetik sıraya (A-Z) dizerek listeliyorum.
 * 
 * * 2. NAVİGASYON KÖPRÜSÜ: Bu sayfa, kullanıcıyı spesifik türlere (Roman, Tarih, Bilim Kurgu vb.) 
 * yönlendiren bir ara yüz görevi görür ve site içi dolaşımı kolaylaştırır.
 * -----------------------------------------------------------------------------------------------------------------
 */

using Microsoft.AspNetCore.Mvc;
using Kitapyurdu.Models;
namespace Kitapyurdu.Controllers
{
    public class KategoriController : Controller
    {
        KitapyurduDbContext db = new KitapyurduDbContext();
        public IActionResult TumKategoriler()
        {
            var kategoriler = db.Kategorilers.OrderBy(x => x.KategoriAdi).ToList();
            return View(kategoriler);
        }
    }
}