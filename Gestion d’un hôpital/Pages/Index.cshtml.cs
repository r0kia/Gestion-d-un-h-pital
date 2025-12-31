using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        var role = HttpContext.Session.GetString("Role");

        if (role == null)
        {
            return RedirectToPage("/Utilisateurs/Login");
        }

        if (role != "Admin")
        {
            return RedirectToPage("/Utilisateurs/Login");
        }

        return Page(); // ✅ ADMIN OK
    }
}
