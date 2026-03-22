using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebCatalog.Models;
using System.IO;

public class ModelsModel : PageModel
{
    private readonly PostgresContext _context;

    public ModelsModel(PostgresContext context)
    {
        _context = context;
    }

    public List<Models3d> Models { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public SelectList CategorySelectList { get; set; } = new SelectList(Enumerable.Empty<Category>());
    public string? SelectedCategoryName { get; set; }

    [BindProperty(SupportsGet = true)]
    public long? SelectedCategoryId { get; set; }

    public async Task OnGetAsync(long? selectedCategoryId = null)
    {
        SelectedCategoryId = selectedCategoryId ?? 0; // ✅ 0 = все категории

        // Все категории
        Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
        CategorySelectList = new SelectList(Categories, "Id", "Name", SelectedCategoryId);

        SelectedCategoryName = Categories.FirstOrDefault(c => c.Id == SelectedCategoryId)?.Name;

        // ✅ ВОССТАНОВИЛ Include для картинок!
        var query = _context.Models3ds
            .Include(m => m.Categories)  // ✅ Картинки и категории
            .AsQueryable();

        // Фильтр по категории (0 = все)
        if (SelectedCategoryId.HasValue && SelectedCategoryId.Value > 0)
        {
            query = query.Where(m => m.CategoriesId == SelectedCategoryId.Value);
        }

        Models = await query
            .OrderByDescending(m => m.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnGetDownloadAsync(long id)
    {
        var model = await _context.Models3ds.FindAsync(id);
        if (model == null || string.IsNullOrEmpty(model.FilePath))
            return NotFound();

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", model.FilePath.TrimStart('/'));
        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        var mimeType = "application/octet-stream";
        var fileName = model.Name + Path.GetExtension(filePath ?? "");

        return File(fileBytes, mimeType, fileName);
    }
}
