using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Services
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public ServiceInfo Service { get; set; } = new ServiceInfo();

        public IActionResult OnPost()
        {
            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";
                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = "INSERT INTO Services (NomService, Description) VALUES (@n, @d)";
                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", Service.NomService);
                cmd.Parameters.AddWithValue("@d", (object?)Service.Description ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return Page();
            }

            return RedirectToPage("/Services/Services");
        }

        public class ServiceInfo
        {
            public string NomService { get; set; }
            public string Description { get; set; }
        }
    }
}
