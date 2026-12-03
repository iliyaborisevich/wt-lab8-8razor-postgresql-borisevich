using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_borisevich.Data;
using wt_lab8_8razor_postgresql_borisevich.Models;

namespace wt_lab8_8razor_postgresql_borisevich.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Car> Cars { get; set; } = new();

    public async Task OnGetAsync()
    {
        Cars = await _context.Cars.OrderBy(c => c.Id).ToListAsync();
    }
}