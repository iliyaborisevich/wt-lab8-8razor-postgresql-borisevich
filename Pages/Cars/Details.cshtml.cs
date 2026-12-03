using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab8_8razor_postgresql_borisevich.Data;
using wt_lab8_8razor_postgresql_borisevich.Models;

namespace wt_lab8_8razor_postgresql_borisevich.Pages.Cars;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public Car Car { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        Car = await _context.Cars.FindAsync(id);
        if (Car == null) return NotFound();
        return Page();
    }
}