using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_borisevich.Data;
using wt_lab5_5razor_borisevich.Models;

namespace wt_lab5_5razor_borisevich.Pages.Cars;

public class DetailsModel : PageModel
{
    public Car? Car { get; set; }

    public IActionResult OnGet(int id)
    {
        Car = CarStore.Cars.FirstOrDefault(x => x.Id == id);
        if (Car == null)
        {
            return NotFound();
        }
        return Page();
    }
}