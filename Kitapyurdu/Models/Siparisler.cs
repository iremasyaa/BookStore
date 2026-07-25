/* * -----------------------------------------------------------------------------------------------------------------
 * SİPARİŞLER MODELİ - SÜREÇ YÖNETİMİ VE VERİ BAĞLANTI MERKEZİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, satış işleminin başladığı andan teslimata kadar geçen yaşam döngüsünü yönetmek için tasarladım.
 * Veritabanı mimarisindeki iki temel görevi şudur:
 * 
 * * * 1. DURUM VE SÜREÇ TAKİBİ: Sipariş sadece bir kayıt değil, yaşayan bir süreçtir. 'Durum' alanı üzerinden
 * siparişin "Hazırlanıyor", "Kargoya Verildi" veya "Teslim Edildi" gibi aşamalarını yönetiyorum. 
 * Böylece hem yönetici hem de müşteri siparişin şu an nerede olduğunu anlık olarak takip edebilir.
 * 
 * * * 2. İLİŞKİSEL KAVŞAK NOKTASI: Bu tablo projenin merkezidir. Kullanıcıyı (Kim?), Kargo firmasını (Nasıl?),
 * Ödeme Yöntemini (Ne ile?) ve Sipariş Detaylarını (Ne aldı?) tek bir çatı altında topluyorum. 
 * 'ToplamTutar' alanını burada tutarak, her seferinde alt satırları tek tek toplama maliyetinden kurtuluyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Siparisler
{
    public int SiparisId { get; set; }

    public int KullaniciId { get; set; }

    public DateTime? Tarih { get; set; }

    public decimal ToplamTutar { get; set; }

    public string? Durum { get; set; }

    public int? KargoId { get; set; }

    public string? OdemeTipi { get; set; }

    public string TeslimatAdresi { get; set; } = null!;

    public virtual KargoFirmalari? Kargo { get; set; }

    public virtual Kullanicilar Kullanici { get; set; } = null!;

    public virtual ICollection<SiparisDetaylari> SiparisDetaylaris { get; set; } = new List<SiparisDetaylari>();
}
