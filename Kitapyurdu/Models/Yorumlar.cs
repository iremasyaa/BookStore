/* * -----------------------------------------------------------------------------------------------------------------
 * YORUMLAR MODELİ - SOSYAL KANIT VE İÇERİK DENETİMİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıfı, kullanıcıların kitaplarla etkileşime girmesini sağlamak ve e-ticaretin kalbi olan 
 * 'Sosyal Kanıt' mekanizmasını yönetmek için tasarladım.
 * Veritabanı yapısındaki stratejik önemi şudur:
 * 
 * * * 1. GÜVEN VE KARAR DESTEK: Müşteriler kitap satın alırken diğer okurların deneyimlerine güvenir.
 * Burada tutulan 'Puan' ve 'YorumMetni', kitabın satış başarısını doğrudan etkiler. Bu verileri
 * kullanarak kitap detay sayfasında ortalama puanları hesaplıyor ve müşteri güvenini kazanıyorum.
 * 
 * * * 2. MODERASYON (FİLTRELEME): Her yazılanın direkt sitede görünmesi risklidir (küfür, spam vb.).
 * Bu yüzden 'OnayDurumu' alanını ekledim. Yorum veritabanına girer ama admin panelinden ben
 * "Onayla" diyene kadar arayüzde görünmez. Bu sayede platformun kalitesini koruyan bir güvenlik bariyeri kurdum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Yorumlar
{
    public int YorumId { get; set; }

    public int KullaniciId { get; set; }

    public int KitapId { get; set; }

    public string? YorumMetni { get; set; }

    public int? Puan { get; set; }

    public DateTime? Tarih { get; set; }

    public bool? OnayDurumu { get; set; }

    public virtual Kitaplar Kitap { get; set; } = null!;

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}
