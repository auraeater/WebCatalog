using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebCatalog.Models;

public class RegisterModel : PageModel
{
    private readonly PostgresContext _context;

    public RegisterModel(PostgresContext context)
    {
        _context = context;
    }

    [BindProperty]
    public User User { get; set; } = new();

    public string Message { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            // Проверка, существует ли логин
            if (await _context.Users.AnyAsync(u => u.Login == User.Login))
            {
                Message = "Логин уже существует!";
                return Page();
            }

            // Хэширование пароля
            var hashedPassword = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: User.Password,
                salt: new byte[128 / 8], // Для реальной безопасности сгенерировать уникальный salt
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            User.Password = hashedPassword;

            // Добавление нового пользователя в базу
            _context.Users.Add(User);
            await _context.SaveChangesAsync();

            // Сохранение данных в сессии
            HttpContext.Session.SetString("UserId", User.Id.ToString());
            HttpContext.Session.SetString("UserLogin", User.Login);

            // Перенаправление на личный кабинет
            Message = "Регистрация успешна! Добро пожаловать в личный кабинет.";
            return RedirectToPage("/UserDashboard"); // Страница личного кабинета
        }

        // Если форма не валидна, возвращаемся на ту же страницу с сообщениями об ошибках
        return Page();
    }
}