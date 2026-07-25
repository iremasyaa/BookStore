/* * -----------------------------------------------------------------------------------------------------------------
 * SİPARİŞ DETAYLARI MODELİ - FİYAT GÜVENLİĞİ VE FATURA SATIRLARI
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, bir siparişin içindeki her bir kitabı ayrı ayrı yönetmek için tasarladım.
 * Veritabanı mimarisindeki en kritik görevi şudur:
 * 
 * * 1. FİYAT DONDURMA: E-ticarette ürün fiyatları sürekli değişir. Ancak bir kitap 
 * satıldığı anda, o anki fiyatı alıp bu tabloya 'BirimFiyat' olarak kaydediyorum. Böylece yarın kitaba 
 * zam gelse bile, müşterinin geçmiş siparişindeki fiyat değişmez ve muhasebe tutarlılığını sağlarım.
 * 
 * * 2. DETAYLANDIRMA: Ana 'Siparişler' tablosunda sadece "Toplam Tutar" yazarken, burada o tutarın 
 * hangi kitaplardan, kaçar adetle oluştuğunun dökümünü tutuyorum. Faturanın detay satırları burasıdır.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class SiparisDetaylari
{
    public int DetayId { get; set; }

    public int SiparisId { get; set; }

    public int KitapId { get; set; }

    public int Adet { get; set; }

    public decimal BirimFiyat { get; set; }

    public virtual Kitaplar Kitap { get; set; } = null!;

    public virtual Siparisler Siparis { get; set; } = null!;
}
