using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebCatalog.Models;

public class AddModelModel : PageModel
{
    private readonly PostgresContext _context;
    private readonly IWebHostEnvironment _environment;

    public AddModelModel(PostgresContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public string Name { get; set; }

    [BindProperty]
    public long CategoriesId { get; set; }

    [BindProperty]
    public long UsersId { get; set; }  // ← ДОБАВЬ ЭТО! ID текущего пользователя

    [BindProperty]
    public IFormFile ModelFile { get; set; }

    [BindProperty]
    public IFormFile Image { get; set; }

    public string Message { get; set; }
    public List<Category> Categories { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Categories = await _context.Categories.ToListAsync<Category>();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            // Тестовый UsersId (замени 1 на реальный ID из БД users)
            UsersId = 1;

            // Сохраняем файлы...
            var imagePath = Path.Combine(_environment.WebRootPath, "images", Image.FileName);
            using (var fileStream = new FileStream(imagePath, FileMode.Create))
            {
                await Image.CopyToAsync(fileStream);
            }

            var modelPath = Path.Combine(_environment.WebRootPath, "models", ModelFile.FileName);
            using (var fileStream = new FileStream(modelPath, FileMode.Create))
            {
                await ModelFile.CopyToAsync(fileStream);
            }

            var newModel = new Models3d
            {
                Name = Name,
                CategoriesId = CategoriesId,
                UsersId = UsersId,  // ← Обязательное поле!
                FilePath = modelPath,
                Imageurl = $"/images/{Image.FileName}",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Models3ds.Add(newModel);
            await _context.SaveChangesAsync();

            Message = "Модель успешно добавлена!";
            return RedirectToPage("/UserDashboard");
        }

        // Если валидация не прошла
        Categories = await _context.Categories.ToListAsync<Category>();
        return Page();
    }
}
