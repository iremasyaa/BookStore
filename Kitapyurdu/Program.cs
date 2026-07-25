/* -----------------------------------------------------------------------------------------------------------------
 * UYGULAMA BAÞLATMA YAPILANDIRMASI (PROGRAM.CS) - MIDDLEWARE BORU HATTI
 * -----------------------------------------------------------------------------------------------------------------
 * Bu dosya, uygulamanýn yaþam döngüsünü yönetir.
 *
 * 1. BAÐIMLILIK ENJEKSÝYONU (DEPENDENCY INJECTION):
 * `builder.Services` bölümünde uygulamaya yetenekler kazandýrýrýz.
 * - `AddSession()`: Sepet ve Üye Giriþi için geçici hafýzayý açar.
 * - `AddHttpContextAccessor()`: View'larýn içinde (Layout gibi) Session'a eriþebilmemizi saðlar.
 *
 * 2. MIDDLEWARE BORU HATTI (PIPELINE):
 * `app.Use...` komutlarý, gelen isteðin (Request) hangi aþamalardan geçeceðini belirler.
 * Sýralama kritiktir: Önce `UseSession` çalýþmalý ki, sonra gelen isteklerde kullanýcýyý tanýyabilelim.
 * -----------------------------------------------------------------------------------------------------------------
 */

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
