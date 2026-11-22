using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_borisevich.Data;
using wt_lab5_5razor_borisevich.Models;

namespace wt_lab5_5razor_borisevich.Pages.Cars;

public class IndexModel : PageModel
{
    public List<Car> Cars { get; set; } = new();

    public void OnGet()
    {
        Cars = CarStore.Cars;
    }
}