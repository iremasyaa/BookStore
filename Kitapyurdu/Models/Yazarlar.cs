/* * -----------------------------------------------------------------------------------------------------------------
 * YAZARLAR MODELİ - KATALOG MİMARİSİ VE KÜLTÜREL BAĞ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, kitapların yaratıcılarını yönetmek ve kullanıcı ile eser arasındaki bağı güçlendirmek için tasarladım.
 * Veritabanı yapısındaki temel misyonu şudur:
 * 
 * * * 1. KİMLİK VE GÖRSEL DENEYİM: E-ticaret sitemizi kuru bir ürün listesinden ayırmak için 'Biyografi' 
 * ve 'YazarResimYolu' alanlarını ekledim. Kullanıcı yazarı tanıdığında ve resmini gördüğünde, satın alma 
 * isteği artar. Burası, veriyi sadece metin olmaktan çıkarıp kültürel bir içeriğe dönüştürdüğüm yerdir.
 * 
 * * * 2. İLİŞKİSEL FİLTRELEME (NAVİGASYON): `Kitaplars` koleksiyonu sayesinde, sistemin "Bu yazarın diğer kitapları" 
 * özelliğini çalıştırmasını sağlıyorum. Veritabanında kitapları yazara bağlayarak, kullanıcıların katalogda 
 * yazar bazlı dikey gezinti (drill-down) yapabilmesinin teknik altyapısını kuruyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Yazarlar
{
    public int YazarId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string? Biyografi { get; set; }
    public string? YazarResimYolu { get; set; }

    public string? Cinsiyet { get; set; }

    public string? Uyruk { get; set; }

    public virtual ICollection<Kitaplar> Kitaplars { get; set; } = new List<Kitaplar>();
}