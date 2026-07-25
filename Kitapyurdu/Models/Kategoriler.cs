/* * -----------------------------------------------------------------------------------------------------------------
 * KATEGORİLER MODELİ - VERİ SINIFLANDIRMA VE NAVİGASYON ALTYAPISI
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, projemdeki kitapları sistematik bir düzen içinde tutmak ve kullanıcıların aradıklarını
 * kolayca bulabilmesini sağlamak için tasarladım. Mimari işlevim şudur:
 * 
 * * 1. VERİ ORGANİZASYONU: Kitapları veritabanında rastgele yığınlar halinde değil, belirli türler 
 * (Roman, Tarih, Bilim vb.) altında gruplayarak veri bütünlüğünü ve düzenini sağlıyorum.
 * 
 * * 2. İLİŞKİSEL BAĞ (ONE-TO-MANY): Bir kategorinin altında yüzlerce kitap olabileceği gerçeğini 
 * 'ICollection' yapısı ile modeledim. Bu sayede, örneğin 'Tarih' kategorisi üzerinden veritabanına sorgu attığımda, 
 * o türe ait tüm kitaplara tek bir bağlantı üzerinden erişebiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Kategoriler
{
    public int KategoriId { get; set; }

    public string KategoriAdi { get; set; } = null!;

    public virtual ICollection<Kitaplar> Kitaplars { get; set; } = new List<Kitaplar>();
}
