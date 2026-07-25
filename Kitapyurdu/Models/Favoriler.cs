/* * -----------------------------------------------------------------------------------------------------------------
 * FAVORİLER MODELİ - İLİŞKİSEL VERİ KÖPRÜSÜ (JUNCTION TABLE)
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıf, veritabanı tasarımında Kullanıcılar ve Kitaplar arasındaki 'Çoka-Çok' (Many-to-Many) 
 * ilişkiyi çözümlemek için oluşturduğum 'Ara Tablo' (Bridge/Junction Table) modelidir.
 * Mimari işlevi şudur:
 * * 1. İLİŞKİ YÖNETİMİ: Bir kullanıcı birden fazla kitabı beğenebilir, bir kitap da birden fazla kullanıcı 
 * tarafından beğenilebilir. Bu karmaşık ilişkiyi 'KullaniciId' ve 'KitapId' çiftlerini tutarak 
 * basit ve normalize edilmiş bir yapıda saklıyorum.
 * 
 * * 2. VERİ BÜTÜNLÜĞÜ: Foreign Key (Yabancı Anahtar) tanımları sayesinde, 
 * olmayan bir kitabın veya silinmiş bir kullanıcının favori listesinde kalmasını veritabanı seviyesinde engelliyorum.
 * 
 * * 3. NAVİGASYON ÖZELLİKLERİ: 'virtual' anahtar kelimesi ile tanımladığım özellikler sayesinde, 
 * Entity Framework'ün bu tablo üzerinden ilişkili Kitap veya Kullanıcı detaylarına erişebilmesini sağlıyorum.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;

namespace Kitapyurdu.Models;

public partial class Favoriler
{
    public int FavoriId { get; set; }

    public int KullaniciId { get; set; }

    public int KitapId { get; set; }

    public virtual Kitaplar Kitap { get; set; } = null!;

    public virtual Kullanicilar Kullanici { get; set; } = null!;
}
