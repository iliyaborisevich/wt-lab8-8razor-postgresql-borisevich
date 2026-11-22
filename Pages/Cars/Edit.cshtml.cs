using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_borisevich.Data;
using wt_lab5_5razor_borisevich.Models;

namespace wt_lab5_5razor_borisevich.Pages.Cars;

public class EditModel : PageModel
{
    [BindProperty]
    public Car? EditedCar { get; set; }

    public IActionResult OnGet(int id)
    {
        EditedCar = CarStore.Cars.FirstOrDefault(x => x.Id == id);
        if (EditedCar == null) return NotFound();
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        var existing = CarStore.Cars.FirstOrDefault(x => x.Id == EditedCar!.Id);
        if (existing != null)
        {
            existing.Brand = EditedCar!.Brand;
            existing.Model = EditedCar.Model;
            existing.Year = EditedCar.Year;
            existing.PricePerDay = EditedCar.PricePerDay;
            existing.IsAvailable = EditedCar.IsAvailable;
        }

        return RedirectToPage("./Index");
    }
}