/* * -----------------------------------------------------------------------------------------------------------------
 * KITAPYURDU DB CONTEXT - VERİTABANI BAĞLANTI MERKEZİ
 * -----------------------------------------------------------------------------------------------------------------
 * Bu sınıf, projemin kodları ile SQL Server veritabanı arasındaki iletişim köprüsüdür.
 * Burada şu 4 temel stratejiyi uyguladım:
 * 
 * * 1. TABLO BAĞLANTILARI: Kod tarafında oluşturduğum sınıfları (Kitaplar, Siparişler vb.) 
 * SQL'deki tablolarla burada eşleştirdim ve birbirine bağladım.
 * 
 * * 2. DETAYLI AYARLAR: Tabloların kurallarını (hangi alan zorunlu, hangisi sayısal değer, 
 * hangisi tarih formatında olacak) tek tek burada kodlayarak yapıyı sağlamlaştırdım.
 * 
 * * 3. SQL ÖZELLİKLERİ: SQL tarafında yazdığım otomatik işlemleri (Trigger) ve özel listeleri (View) 
 * projeme buradan tanıtarak sistemin hatasız çalışmasını sağladım.
 * 
 * * 4. SİLME GÜVENLİĞİ: Bir veriyi sildiğimde, ona bağlı diğer verilerin (örneğin eski sipariş kayıtlarının) 
 * bozulmasını veya kaybolmasını engelleyen koruma kuralını burada yazdım.
 * -----------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Kitapyurdu.Models;

public partial class KitapyurduDbContext : DbContext
{
    public KitapyurduDbContext()
    {
    }

    public KitapyurduDbContext(DbContextOptions<KitapyurduDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Favoriler> Favorilers { get; set; }

    public virtual DbSet<KargoFirmalari> KargoFirmalaris { get; set; }

    public virtual DbSet<Kategoriler> Kategorilers { get; set; }

    public virtual DbSet<Kitaplar> Kitaplars { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    public virtual DbSet<Sepet> Sepets { get; set; }

    public virtual DbSet<SiparisDetaylari> SiparisDetaylaris { get; set; }

    public virtual DbSet<Siparisler> Siparislers { get; set; }

    public virtual DbSet<KitapDetaylari> VwKitapDetaylaris { get; set; }

    public virtual DbSet<Yayinevleri> Yayinevleris { get; set; }

    public virtual DbSet<Yazarlar> Yazarlars { get; set; }

    public virtual DbSet<Yorumlar> Yorumlars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=iremasya_\\SQLEXPRESS;Database=KitapyurduDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Favoriler>(entity =>
        {
            entity.HasKey(e => e.FavoriId).HasName("PK__Favorile__54FD1FC4FE6F2784");

            entity.ToTable("Favoriler");

            entity.Property(e => e.FavoriId).HasColumnName("FavoriID");
            entity.Property(e => e.KitapId).HasColumnName("KitapID");
            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");

            entity.HasOne(d => d.Kitap).WithMany(p => p.Favorilers)
                .HasForeignKey(d => d.KitapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Favoriler__Kitap__75A278F5");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Favorilers)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Favoriler__Kulla__74AE54BC");
        });

        modelBuilder.Entity<KargoFirmalari>(entity =>
        {
            entity.HasKey(e => e.KargoId).HasName("PK__KargoFir__8E5A959B2D507C3B");

            entity.ToTable("KargoFirmalari");

            entity.Property(e => e.KargoId).HasColumnName("KargoID");
            entity.Property(e => e.FirmaAdi).HasMaxLength(50);
        });

        modelBuilder.Entity<Kategoriler>(entity =>
        {
            entity.HasKey(e => e.KategoriId).HasName("PK__Kategori__1782CC92A396C42A");

            entity.ToTable("Kategoriler", tb => tb.HasTrigger("trg_KategoriKontrol"));

            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.KategoriAdi).HasMaxLength(100);
        });

        modelBuilder.Entity<Kitaplar>(entity =>
        {
            entity.HasKey(e => e.KitapId).HasName("PK__Kitaplar__89491B2C7A964FE8");

            entity.ToTable("Kitaplar");

            entity.Property(e => e.KitapId).HasColumnName("KitapID");
            entity.Property(e => e.EklenmeTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Fiyat).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.KitapAdi).HasMaxLength(200);
            entity.Property(e => e.ResimYolu).HasMaxLength(250);
            entity.Property(e => e.StokAdedi).HasDefaultValue(0);
            entity.Property(e => e.YayineviId).HasColumnName("YayineviID");
            entity.Property(e => e.YazarId).HasColumnName("YazarID");

            entity.HasOne(d => d.Kategori).WithMany(p => p.Kitaplars)
                .HasForeignKey(d => d.KategoriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kitaplar__Katego__59063A47");

            entity.HasOne(d => d.Yayinevi).WithMany(p => p.Kitaplars)
                .HasForeignKey(d => d.YayineviId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kitaplar__Yayine__5812160E");

            entity.HasOne(d => d.Yazar).WithMany(p => p.Kitaplars)
                .HasForeignKey(d => d.YazarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kitaplar__YazarI__571DF1D5");
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("PK__Kullanic__E011F09B98EE475D");

            entity.ToTable("Kullanicilar", tb => tb.HasTrigger("trg_UyeKontrol"));

            entity.HasIndex(e => e.Email, "UQ__Kullanic__A9D105347F816930").IsUnique();

            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");
            entity.Property(e => e.Ad).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.KayitTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Rol).HasMaxLength(20);
            entity.Property(e => e.Sifre).HasMaxLength(50);
            entity.Property(e => e.Soyad).HasMaxLength(50);
            entity.Property(e => e.Telefon).HasMaxLength(20);
        });

        modelBuilder.Entity<Sepet>(entity =>
        {
            entity.HasKey(e => e.SepetId).HasName("PK__Sepet__97CA09D3B743034F");

            entity.ToTable("Sepet");

            entity.Property(e => e.SepetId).HasColumnName("SepetID");
            entity.Property(e => e.Adet).HasDefaultValue(1);
            entity.Property(e => e.EklenmeTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.KitapId).HasColumnName("KitapID");
            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");

            entity.HasOne(d => d.Kitap).WithMany(p => p.Sepets)
                .HasForeignKey(d => d.KitapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sepet__KitapID__693CA210");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Sepets)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sepet__Kullanici__68487DD7");
        });

        modelBuilder.Entity<SiparisDetaylari>(entity =>
        {
            entity.HasKey(e => e.DetayId).HasName("PK__SiparisD__8E8164A59F673A7D");

            entity.ToTable("SiparisDetaylari", tb =>
                {
                    tb.HasTrigger("trg_FavoriKontrol");
                    tb.HasTrigger("trg_StokKontrol");
                });

            entity.Property(e => e.DetayId).HasColumnName("DetayID");
            entity.Property(e => e.BirimFiyat).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.KitapId).HasColumnName("KitapID");
            entity.Property(e => e.SiparisId).HasColumnName("SiparisID");

            entity.HasOne(d => d.Kitap).WithMany(p => p.SiparisDetaylaris)
                .HasForeignKey(d => d.KitapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SiparisDe__Kitap__656C112C");

            entity.HasOne(d => d.Siparis).WithMany(p => p.SiparisDetaylaris)
                .HasForeignKey(d => d.SiparisId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SiparisDe__Sipar__6477ECF3");
        });

        modelBuilder.Entity<Siparisler>(entity =>
        {
            entity.HasKey(e => e.SiparisId).HasName("PK__Siparisl__C3F03BDD8E747F74");

            entity.ToTable("Siparisler");

            entity.Property(e => e.SiparisId).HasColumnName("SiparisID");
            entity.Property(e => e.Durum)
                .HasMaxLength(50)
                .HasDefaultValue("Sipariş Alındı");
            entity.Property(e => e.KargoId).HasColumnName("KargoID");
            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");
            entity.Property(e => e.OdemeTipi)
                .HasMaxLength(50)
                .HasDefaultValue("Kredi Kartı");
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ToplamTutar).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Kargo).WithMany(p => p.Siparislers)
                .HasForeignKey(d => d.KargoId)
                .HasConstraintName("FK__Siparisle__Kargo__60A75C0F");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Siparislers)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Siparisle__Kulla__5DCAEF64");
        });

        modelBuilder.Entity<KitapDetaylari>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_KitapDetaylari");

            entity.Property(e => e.Fiyat).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.KategoriAdi).HasMaxLength(100);
            entity.Property(e => e.KategoriId).HasColumnName("KategoriID");
            entity.Property(e => e.KitapAdi).HasMaxLength(200);
            entity.Property(e => e.KitapId).HasColumnName("KitapID");
            entity.Property(e => e.OrtalamaPuan).HasColumnType("decimal(3, 1)");
            entity.Property(e => e.ResimYolu).HasMaxLength(250);
            entity.Property(e => e.StokDurumu).HasMaxLength(20);
            entity.Property(e => e.YayineviAdi).HasMaxLength(100);
            entity.Property(e => e.YayineviId).HasColumnName("YayineviID");
            entity.Property(e => e.YazarAdi).HasMaxLength(100);
            entity.Property(e => e.YazarId).HasColumnName("YazarID");
        });

        modelBuilder.Entity<Yayinevleri>(entity =>
        {
            entity.HasKey(e => e.YayineviId).HasName("PK__Yayinevl__3006C9783B5E8431");

            entity.ToTable("Yayinevleri");

            entity.Property(e => e.YayineviId).HasColumnName("YayineviID");
            entity.Property(e => e.YayineviAdi).HasMaxLength(100);
        });

        modelBuilder.Entity<Yazarlar>(entity =>
        {
            entity.HasKey(e => e.YazarId).HasName("PK__Yazarlar__CF636CC1B7C1D5E6");

            entity.ToTable("Yazarlar");

            entity.Property(e => e.YazarId).HasColumnName("YazarID");
            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.Cinsiyet).HasMaxLength(10);
            entity.Property(e => e.Uyruk).HasMaxLength(20);
        });

        modelBuilder.Entity<Yorumlar>(entity =>
        {
            entity.HasKey(e => e.YorumId).HasName("PK__Yorumlar__F2BE14C83DFAB2BA");

            entity.ToTable("Yorumlar", tb => tb.HasTrigger("trg_YorumKontrol"));

            entity.Property(e => e.YorumId).HasColumnName("YorumID");
            entity.Property(e => e.KitapId).HasColumnName("KitapID");
            entity.Property(e => e.KullaniciId).HasColumnName("KullaniciID");
            entity.Property(e => e.OnayDurumu).HasDefaultValue(true);
            entity.Property(e => e.Tarih)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Kitap).WithMany(p => p.Yorumlars)
                .HasForeignKey(d => d.KitapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Yorumlar__KitapI__6EF57B66");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Yorumlars)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Yorumlar__Kullan__6E01572D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
