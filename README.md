# BookStore – Online Bookstore Web Application

An online bookstore inspired by Kitapyurdu.com, built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core** and **SQL Server**. The application has three roles (customer, publisher/company and admin), each with its own panel.

> The Visual Studio solution inside this repository is named `Kitapyurdu`.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/Entity_Framework-Core-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?logo=bootstrap&logoColor=white)

## Features

**Customers**
- Browse books by category, publisher and author; keyword search and sorting
- Book detail pages with ratings and comments
- Shopping cart, checkout and order history with order details
- Favorites list, and editing or deleting their own comments
- Account page for updating personal information
- "Try your luck" button that opens a random book

**Publisher / company panel**
- Dashboard with the company's sales
- Stock tracking and stock updates
- Order status and shipping company management

**Admin panel**
- Dashboard with store statistics
- CRUD for books (with cover image upload), authors, categories and publishers
- Order management and status updates
- Comment moderation (approve / remove) and member management

## Database

The SQL Server database (`KitapyurduDB`) contains 11 tables: books, authors, categories, publishers, users, cart, favorites, orders, order details, comments and shipping companies.

Beyond the tables, `script.sql` also includes:
- **Stored procedures:** `sp_KitapAra`, `sp_KitapFiltrele`, `sp_SepeteEkle`, `sp_SiparisOlustur`, `sp_UyeKayit`, `sp_AdminIstatistik`
- **Functions:** `fn_OrtalamaPuan` (average rating), `fn_StokDurum` (stock status), `fn_SiparisDurum` (order status)
- **View:** `vw_KitapDetaylari`

## Architecture

- **MVC pattern:** 9 controllers (Home, Kitap, Yazar, Kategori, Yayinevi, Sepet, Account, Admin, Firma) with Razor views
- **Data access:** Entity Framework Core (database-first `KitapyurduDbContext`)
- **Authentication:** session-based sign-in with role-based redirects (`Uye`, `Firma`, `Admin`)
- **UI:** Razor views with Bootstrap, separate layouts for the admin and company panels

## Getting started

**Requirements:** .NET 8 SDK, SQL Server (Express is enough), Visual Studio 2022 or VS Code

1. Clone the repository:
   ```bash
   git clone https://github.com/iremasyaa/BookStore.git
   ```
2. Create the database by running `Kitapyurdu/script.sql` in SQL Server Management Studio.
3. Update the connection string in `Kitapyurdu/appsettings.json` with your own SQL Server instance:
   ```json
   "DefaultConnection": "Server=YOUR_SERVER\\SQLEXPRESS;Database=KitapyurduDB;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
4. Run the project:
   ```bash
   cd Kitapyurdu
   dotnet run
   ```

## Project structure

```
Kitapyurdu/
├── Controllers/   # MVC controllers for each area
├── Models/        # EF Core entities and view models
├── Views/         # Razor views (customer, admin and company panels)
├── wwwroot/       # Static files and book / author images
└── script.sql     # Database schema, procedures, functions and view
```

---

<details>
<summary>🇹🇷 Türkçe</summary>

Kitapyurdu.com'dan esinlenerek ASP.NET Core MVC (.NET 8), Entity Framework Core ve SQL Server ile geliştirilmiş bir online kitap satış uygulaması. Müşteri, yayınevi/firma ve yönetici olmak üzere üç rol ve her rol için ayrı bir panel içerir.

- **Müşteri:** kategori, yayınevi ve yazara göre listeleme, arama ve sıralama; yorum ve puanlama; sepet, sipariş ve favoriler
- **Firma paneli:** satış özeti, stok takibi, sipariş durumu ve kargo yönetimi
- **Yönetici paneli:** istatistikler; kitap, yazar, kategori ve yayınevi yönetimi; sipariş, yorum ve üye yönetimi
- **Veritabanı:** 11 tablo, 6 stored procedure, 3 fonksiyon ve 1 view (`script.sql`)

Kurulum için yukarıdaki *Getting started* adımlarını izleyebilirsiniz.

</details>

## Author

**İrem Altun** – Computer Engineering student at Atatürk University
[LinkedIn](https://www.linkedin.com/in/%C4%B1remaltun/) · [GitHub](https://github.com/iremasyaa)
