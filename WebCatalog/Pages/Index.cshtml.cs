using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebCatalog.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class IndexModel : PageModel
{
    private readonly PostgresContext _context;

    public IndexModel(PostgresContext context)
    {
        _context = context;
    }

    [BindProperty]
    public LoginViewModel LoginInput { get; set; } = new();

    public string Message { get; set; } = "";
    public string? UserLogin => HttpContext.Session.GetString("UserLogin");
    public List<Models3d> Models { get; set; } = new(); // Список моделей для отображения на странице

    // Метод GET для загрузки всех моделей
    public async Task OnGetAsync()
    {
        // Загружаем все модели для страницы
        Models = await _context.Models3ds
            .Include(m => m.Categories) // Загружаем связанные категории
            .Include(m => m.Users) // Загружаем связанные пользователей
            .Take(10) // Лимит на 10 моделей
            .ToListAsync();
    }

    // Метод для обработки входа
    public async Task<IActionResult> OnPostAsync()
    {
        // Ищем пользователя с указанным логином
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Login == LoginInput.Login);

        if (user != null)
        {
            // Сравниваем хэшированные пароли
            var hashedPassword = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: LoginInput.Password,
                salt: new byte[128 / 8], // Для безопасности должен быть уникальный salt
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            if (user.Password == hashedPassword)
            {
                // Сохраняем данные пользователя в сессии
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserLogin", user.Login);

                // Перенаправляем на личный кабинет пользователя
                return RedirectToPage("/UserDashboard");
            }
        }

        // Если логин или пароль неверны
        Message = "Неверный логин или пароль!";
        return Page();
    }

    // Модель для входа
    public class LoginViewModel
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
    }
}