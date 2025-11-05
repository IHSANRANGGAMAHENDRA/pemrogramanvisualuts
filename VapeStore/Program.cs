using VapeStore.Services; // Tambahkan namespace service MongoDB
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using VapeStore.Models;
using BCrypt.Net;
using MongoDB.Driver;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// === Tambahan untuk koneksi MongoDB ===
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoDB"));

builder.Services.AddSingleton<MongoService>();
// === Akhir tambahan ===

// === Authentication & Authorization ===
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});
// === End Authentication ===

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. 
    // You may want to change this for production scenarios.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// === Seed default admin and menu ===
using (var scope = app.Services.CreateScope())
{
    var mongo = scope.ServiceProvider.GetRequiredService<MongoService>();
    
    // Seed Admin
    var admin = mongo.Users.Find(u => u.Email == "admin@coffe123").FirstOrDefault();
    if (admin == null)
    {
        mongo.Users.InsertOne(new User
        {
            Email = "admin@coffe123",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("coffe123"),
            Role = "Admin"
        });
    }
    
    // Seed Menu Coffee Shop - Setiap menu punya gambar unik
    var existingMenu = mongo.Produks.Find(_ => true).FirstOrDefault();
    if (existingMenu == null)
    {
        var menuList = new List<Produk>
        {
            // Coffee Panas - Setiap menu punya gambar unik berbeda
            new Produk { NamaProduk = "Espresso", Kategori = "Espresso", Harga = 15000, Stok = 100, Deskripsi = "Shot kopi espresso klasik yang kuat", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1510591509098-f4fdc6d0ff04?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Americano", Kategori = "Americano", Harga = 18000, Stok = 100, Deskripsi = "Espresso dengan air panas", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1514432324607-09db27f3b75f?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Cappuccino", Kategori = "Cappuccino", Harga = 22000, Stok = 100, Deskripsi = "Espresso dengan susu steamed dan foam", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1572442388796-11668a67e53d?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Cappuccino Caramel", Kategori = "Cappuccino", Harga = 25000, Stok = 100, Deskripsi = "Cappuccino dengan caramel syrup", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1572442388796-11668a67e53d?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Latte", Kategori = "Latte", Harga = 23000, Stok = 100, Deskripsi = "Espresso dengan susu steamed yang creamy", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Latte Vanilla", Kategori = "Latte", Harga = 26000, Stok = 100, Deskripsi = "Latte dengan vanilla syrup", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1544787219-7f47ccb76574?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Latte Hazelnut", Kategori = "Latte", Harga = 26000, Stok = 100, Deskripsi = "Latte dengan hazelnut syrup", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1511920170033-f8396924c348?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Mocha", Kategori = "Mocha", Harga = 27000, Stok = 100, Deskripsi = "Espresso dengan coklat dan susu", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1571928917256-8a8b3d8e9b1c?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Mocha White", Kategori = "Mocha", Harga = 28000, Stok = 100, Deskripsi = "Mocha dengan white chocolate", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1571928917256-8a8b3d8e9b1c?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Macchiato", Kategori = "Coffee", Harga = 20000, Stok = 100, Deskripsi = "Espresso dengan sedikit susu foam", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Caramel Macchiato", Kategori = "Coffee", Harga = 28000, Stok = 100, Deskripsi = "Macchiato dengan caramel", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Flat White", Kategori = "Coffee", Harga = 24000, Stok = 100, Deskripsi = "Espresso dengan susu microfoam", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1514432324607-09db27f3b75f?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Long Black", Kategori = "Americano", Harga = 18000, Stok = 100, Deskripsi = "Espresso dengan air panas lebih banyak", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1514432324607-09db27f3b75f?w=400&h=400&fit=crop&auto=format" },
            new Produk { NamaProduk = "Ristretto", Kategori = "Espresso", Harga = 16000, Stok = 100, Deskripsi = "Espresso shot yang lebih pendek dan kuat", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1510591509098-f4fdc6d0ff04?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Cortado", Kategori = "Coffee", Harga = 21000, Stok = 100, Deskripsi = "Espresso dengan susu steamed sama banyak", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?w=400&h=400&fit=crop&auto=format" },
            
            // Coffee Dingin - Setiap menu punya gambar unik berbeda
            new Produk { NamaProduk = "Iced Coffee", Kategori = "Coffee", Harga = 20000, Stok = 100, Deskripsi = "Kopi dingin klasik", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Iced Latte", Kategori = "Latte", Harga = 25000, Stok = 100, Deskripsi = "Latte dingin yang menyegarkan", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Iced Americano", Kategori = "Americano", Harga = 20000, Stok = 100, Deskripsi = "Americano dingin dengan es", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1514432324607-09db27f3b75f?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Cold Brew", Kategori = "Coffee", Harga = 22000, Stok = 100, Deskripsi = "Kopi yang diseduh dingin selama 12 jam", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400&h=400&fit=crop&auto=format" },
            new Produk { NamaProduk = "Iced Mocha", Kategori = "Mocha", Harga = 29000, Stok = 100, Deskripsi = "Mocha dingin dengan es", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1571928917256-8a8b3d8e9b1c?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Frappuccino", Kategori = "Frappuccino", Harga = 30000, Stok = 100, Deskripsi = "Blended coffee dengan es", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400&h=400&fit=crop&auto=format" },
            new Produk { NamaProduk = "Caramel Frappuccino", Kategori = "Frappuccino", Harga = 32000, Stok = 100, Deskripsi = "Frappuccino dengan caramel", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Mocha Frappuccino", Kategori = "Frappuccino", Harga = 32000, Stok = 100, Deskripsi = "Frappuccino dengan coklat", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1571928917256-8a8b3d8e9b1c?w=400&h=400&fit=crop&auto=format" },
            new Produk { NamaProduk = "Iced Cappuccino", Kategori = "Cappuccino", Harga = 24000, Stok = 100, Deskripsi = "Cappuccino dingin", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1572442388796-11668a67e53d?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Vietnamese Iced Coffee", Kategori = "Coffee", Harga = 23000, Stok = 100, Deskripsi = "Kopi Vietnam dengan susu kental manis", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400&h=400&fit=crop&auto=format" },
            new Produk { NamaProduk = "Iced Macchiato", Kategori = "Coffee", Harga = 22000, Stok = 100, Deskripsi = "Macchiato dingin", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Nitro Cold Brew", Kategori = "Coffee", Harga = 28000, Stok = 100, Deskripsi = "Cold brew dengan nitrogen", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1517487881594-2787fef5ebf7?w=400&h=400&fit=crop&auto=format&q=75" },
            new Produk { NamaProduk = "Iced Caramel Latte", Kategori = "Latte", Harga = 28000, Stok = 100, Deskripsi = "Latte dingin dengan caramel", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1461023058943-07fcbe16d735?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Iced Vanilla Latte", Kategori = "Latte", Harga = 28000, Stok = 100, Deskripsi = "Latte dingin dengan vanilla", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1544787219-7f47ccb76574?w=400&h=400&fit=crop&q=75" },
            
            // Tea - Setiap menu punya gambar unik berbeda
            new Produk { NamaProduk = "Green Tea", Kategori = "Tea", Harga = 15000, Stok = 100, Deskripsi = "Teh hijau segar", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Iced Green Tea", Kategori = "Tea", Harga = 17000, Stok = 100, Deskripsi = "Teh hijau dingin", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Chai Latte", Kategori = "Tea", Harga = 22000, Stok = 100, Deskripsi = "Teh chai dengan susu", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=400&h=400&fit=crop&auto=format" },
            
            // Makanan Ringan - Setiap menu punya gambar unik berbeda
            new Produk { NamaProduk = "Roti Croissant", Kategori = "Snack", Harga = 18000, Stok = 50, Deskripsi = "Croissant buttery yang renyah", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1555507036-ab1f4038808a?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Roti Croissant Chocolate", Kategori = "Snack", Harga = 22000, Stok = 50, Deskripsi = "Croissant dengan isi coklat", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1509440159596-0249088772ff?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Roti Sandwich", Kategori = "Food", Harga = 25000, Stok = 50, Deskripsi = "Sandwich dengan telur dan sayuran", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1528735602780-2552fd46c7af?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Roti Bagel", Kategori = "Snack", Harga = 20000, Stok = 50, Deskripsi = "Bagel dengan cream cheese", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1586444248902-2f64eddc13df?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Roti Donut", Kategori = "Dessert", Harga = 15000, Stok = 50, Deskripsi = "Donut manis dan lembut", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1573230362640-1ba3b1e19c58?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Roti Cinnamon Roll", Kategori = "Dessert", Harga = 23000, Stok = 50, Deskripsi = "Cinnamon roll dengan glaze", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1607958996343-9882d3d80582?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Kentang Goreng", Kategori = "Snack", Harga = 20000, Stok = 50, Deskripsi = "Kentang goreng crispy", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1573080496219-bb080dd4f877?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Kentang Goreng Keju", Kategori = "Snack", Harga = 25000, Stok = 50, Deskripsi = "Kentang goreng dengan keju", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1573080496219-bb080dd4f877?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Kentang Wedges", Kategori = "Snack", Harga = 22000, Stok = 50, Deskripsi = "Kentang wedges dengan bumbu", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1626082927389-6cd097cdc6ec?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Rice Bowl Teriyaki Chicken", Kategori = "Food", Harga = 35000, Stok = 50, Deskripsi = "Nasi dengan ayam teriyaki", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Rice Bowl Beef Bulgogi", Kategori = "Food", Harga = 38000, Stok = 50, Deskripsi = "Nasi dengan daging bulgogi", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=400&h=400&fit=crop&q=75" },
            new Produk { NamaProduk = "Rice Bowl Salmon", Kategori = "Food", Harga = 42000, Stok = 50, Deskripsi = "Nasi dengan salmon panggang", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=400&h=400&fit=crop&auto=format" },
            new Produk { NamaProduk = "Rice Bowl Vegetarian", Kategori = "Food", Harga = 30000, Stok = 50, Deskripsi = "Nasi dengan sayuran segar", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=400&h=400&fit=crop&q=75" },
            
            // Dessert Tambahan - Setiap menu punya gambar unik berbeda
            new Produk { NamaProduk = "Cheesecake", Kategori = "Dessert", Harga = 28000, Stok = 30, Deskripsi = "Cheesecake lembut dan creamy", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1524351199678-941a58a3df50?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Brownies", Kategori = "Dessert", Harga = 20000, Stok = 30, Deskripsi = "Brownies coklat yang kaya", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?w=400&h=400&fit=crop" },
            new Produk { NamaProduk = "Tiramisu", Kategori = "Dessert", Harga = 30000, Stok = 30, Deskripsi = "Tiramisu klasik Italia", Brand = "PlanetCoffee", GambarUrl = "https://images.unsplash.com/photo-1571877227200-a0d98ea607e9?w=400&h=400&fit=crop" }
        };
        
        mongo.Produks.InsertMany(menuList);
    }
}

app.Run();
