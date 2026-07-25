/* * -----------------------------------------------------------------------------------------------------------------
 * SEPET MODELİ - ALIŞVERİŞ SEPETİ VE VERİ KALICILIĞI
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, kullanıcının satın alma kararından önceki ürün toplama aşamasını yönetmek için tasarladım.
 * Mimari kurgumda bu tablo şu kritik görevleri üstlenir:
 * 
 * * 1. VERİ KALICILIĞI: Sepet verilerini sadece geçici hafızada (Session/Cookie) tutmak yerine,
 * veritabanına fiziksel olarak kaydediyorum. Böylece kullanıcı tarayıcıyı kapatsa veya başka bir cihazdan 
 * giriş yapsa bile sepetindeki ürünleri kaybetmez.
 * 
 * * 2. ARA KATMAN: Bu tablo, 'Kullanıcı' ile 'Kitap' arasındaki geçici bir köprüdür. 
 * Sipariş kesinleşene kadar ürünler burada 'Adet' bilgisiyle birlikte bekletilir.
 * 
 * * 3. PERFORMANS: Navigation Property'ler sayesinde, sepet listesini çekerken tekrar tekrar 
 * sorgu atmadan; kitabın fiyatına, resmine ve adına doğrudan erişebiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Sepet
{
    public int SepetId { get; set; }

    public int KullaniciId { get; set; }

    public int KitapId { get; set; }

    public int? Adet { get; set; }

    public DateTime? EklenmeTarihi { get; set; }

    public virtual Kitaplar Kitap { get; set; } = null!;

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}
