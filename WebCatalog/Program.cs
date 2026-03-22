using Microsoft.EntityFrameworkCore;
using WebCatalog.Models;

var builder = WebApplication.CreateBuilder(args);

// Добавление контекста данных в DI
builder.Services.AddDbContext<PostgresContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавляем сессии в контейнер зависимостей
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Добавляем Razor Pages
builder.Services.AddRazorPages();

var app = builder.Build();

// Настройка middleware для сессий
app.UseSession();

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();