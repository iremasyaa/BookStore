/* * -----------------------------------------------------------------------------------------------------------------
 * KULLANICILAR MODELİ - KİMLİK VE PROFİL YÖNETİMİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, sisteme giriş yapan tüm kullanıcıları (Müşteri, Yönetici, Firma) tek bir çatı altında 
 * toplamak için tasarladım. Veritabanı mimarisindeki rolü şudur:
 * 
 * * 1. KİMLİK VE GÜVENLİK MERKEZİ: Giriş işlemleri için gereken Email/Şifre ikilisini ve 
 * yetkilendirme için kritik olan 'Rol' bilgisini burada tutuyorum. AccountController'daki 
 * güvenlik duvarı bu tabloya bakarak çalışıyor.
 * 
 * * 2. PROFİL VE LOJİSTİK VERİLERİ: Kullanıcının kargo teslimatı için gereken Adres ve Telefon 
 * bilgilerini burada saklayarak, her siparişte tekrar tekrar bilgi girilmesini engelliyorum.
 * 
 * * 3. HAREKET GEÇMİŞİ (ONE-TO-MANY): Bir kullanıcının site üzerindeki tüm ayak izlerini 
 * (Yorumlar, Siparişler, Favoriler) ilişkisel olarak bu tabloya bağladım. Böylece "Bu üyenin 
 * sipariş geçmişini getir" dediğimde tek bir komutla tüm veriye ulaşabiliyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Kullanicilar
{
    public int KullaniciId { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Sifre { get; set; } = null!;

    public string? Telefon { get; set; }

    public string? Adres { get; set; }

    public string? Rol { get; set; } = null!;

    public DateTime? KayitTarihi { get; set; }

    public virtual ICollection<Favoriler> Favorilers { get; set; } = new List<Favoriler>();

    public virtual ICollection<Sepet> Sepets { get; set; } = new List<Sepet>();

    public virtual ICollection<Siparisler> Siparislers { get; set; } = new List<Siparisler>();

    public virtual ICollection<Yorumlar> Yorumlars { get; set; } = new List<Yorumlar>();
}
