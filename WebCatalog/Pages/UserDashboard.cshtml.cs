using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebCatalog.Models;

public class UserDashboardModel : PageModel
{
    private readonly PostgresContext _context;

    public UserDashboardModel(PostgresContext context)
    {
        _context = context;
    }

    public User? User { get; set; }

    public void OnGet()
    {
        // Получаем UserId из сессии
        var userId = HttpContext.Session.GetString("UserId");

        if (userId != null)
        {
            // Находим пользователя по ID
            User = _context.Users.FirstOrDefault(u => u.Id.ToString() == userId);
        }
    }
}