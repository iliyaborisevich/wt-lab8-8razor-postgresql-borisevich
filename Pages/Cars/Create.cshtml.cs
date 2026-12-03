using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab8_8razor_postgresql_borisevich.Data;
using wt_lab8_8razor_postgresql_borisevich.Models;

namespace wt_lab8_8razor_postgresql_borisevich.Pages.Cars;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
public Car NewCar { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _context.Cars.Add(NewCar);
await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}