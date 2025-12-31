using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Gestion_d_un_hopital.Pages.Utilisateurs
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            HttpContext.Session.Clear(); // 🔐 supprimer la session
            return RedirectToPage("/Utilisateurs/Login");
        }
    }
}
