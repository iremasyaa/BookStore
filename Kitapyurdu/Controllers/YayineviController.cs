/* * -----------------------------------------------------------------------------------------------------------------
 * YAYINEVİ CONTROLLER - YAYINEVİ LİSTELEME
 * -----------------------------------------------------------------------------------------------------------------
 * Bu Controller, projedeki tüm yayınevlerinin listelendiği sayfayı yönetir.
 * Temel amacım; kullanıcıların aradıkları yayınevine hızlıca ulaşabilmesi için
 * veritabanındaki kayıtları alfabetik sıraya (A-Z) dizerek sunmaktır.
 * -----------------------------------------------------------------------------------------------------------------
 */


using Microsoft.AspNetCore.Mvc;
using Kitapyurdu.Models;
namespace Kitapyurdu.Controllers
{
    public class YayineviController : Controller
    {
        KitapyurduDbContext db = new KitapyurduDbContext();
        public IActionResult TumYayinevleri()
        {
            var yayinevleri = db.Yayinevleris.OrderBy(x => x.YayineviAdi).ToList();
            return View(yayinevleri);
        }
    }
}