using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_borisevich.Data;
using wt_lab8_8razor_postgresql_borisevich.Models;

namespace wt_lab8_8razor_postgresql_borisevich.Pages.Cars;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Car> Cars { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Cars.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(c => c.Brand.Contains(Search));
        }

        Cars = await query.OrderBy(c => c.Id).ToListAsync();
    }
}