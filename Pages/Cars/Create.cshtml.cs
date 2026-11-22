using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_borisevich.Data;
using wt_lab5_5razor_borisevich.Models;

namespace wt_lab5_5razor_borisevich.Pages.Cars;

public class CreateModel : PageModel
{
    [BindProperty]
    public Car NewCar { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page(); // если есть ошибки валидации, остаемся на странице
        }

        NewCar.Id = CarStore.Cars.Any() ? CarStore.Cars.Max(x => x.Id) + 1 : 1;
        CarStore.Cars.Add(NewCar);
        
        return RedirectToPage("./Index");
    }
}