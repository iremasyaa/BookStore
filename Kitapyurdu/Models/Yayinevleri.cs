/* * -----------------------------------------------------------------------------------------------------------------
 * YAYINEVLERİ MODELİ - YAYINCI BİLGİLERİ VE KİTAP İLİŞKİSİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, veritabanımdaki yayınevi bilgilerini düzenli ve tek bir merkezden yönetmek için tasarladım.
 * Mimari kurgum şu şekildedir:
 * 
 * * 1. VERİ TEKRARINI ÖNLEME: Yayınevi isimlerini her kitap kaydına tekrar tekrar metin olarak yazmak yerine, 
 * burada ayrı bir tabloda tutarak veritabanı boyutunu küçülttüm ve veri tutarlılığını sağladım.
 * 
 * * 2. İLİŞKİSEL BAĞLANTI: Tasarladığım bu yapı sayesinde, bir yayınevine tıkladığımda 
 * o yayınevinin bastığı yüzlerce kitabı tek bir komutla listeleyebiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Yayinevleri
{
    public int YayineviId { get; set; }

    public string YayineviAdi { get; set; } = null!;

    public string? YayineviResimYolu { get; set; }
    public virtual ICollection<Kitaplar> Kitaplars { get; set; } = new List<Kitaplar>();
}
