/* * -----------------------------------------------------------------------------------------------------------------
 * KARGO FİRMALARI MODELİ - LOJİSTİK YÖNETİMİ VE İLİŞKİSEL YAPI
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, projemin lojistik altyapısını yöneten bir referans tablosu olarak tasarladım.
 * Mimari tasarımımda şu iki temel amaca odaklandım:
 * * 1. DİNAMİK YÖNETİM: Kargo firmalarını kodun içine statik (Hardcoded) olarak gömmek yerine,
 * veritabanı tablosu haline getirdim. Böylece Yönetici Panelinden koda hiç dokunmadan 
 * yeni bir kargo firması ekleyebiliyor veya mevcut olanı yönetebiliyorum.
 * 
 * * 2. BİRE-ÇOK İLİŞKİ (ONE-TO-MANY): Veritabanı tasarımımda, bir kargo firmasının birden fazla siparişi
 * taşıyabileceği gerçeğini 'ICollection' koleksiyon yapısıyla modeledim. Bu yapı sayesinde, Entity Framework 
 * üzerinden firmaya ait tüm sipariş geçmişini tek sorguda çekebilmemi sağladım.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class KargoFirmalari
{
    public int KargoId { get; set; }

    public string FirmaAdi { get; set; } = null!;

    public virtual ICollection<Siparisler> Siparislers { get; set; } = new List<Siparisler>();
}
