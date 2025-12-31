using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hôpital.Pages.RendezVous
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int RendezVousID { get; set; }

        public void OnGet(int id)
        {
            RendezVousID = id; // On récupère l'ID du rendez-vous
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM RendezVous WHERE RendezVousID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", RendezVousID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/RendezVous/RendezVous");
        }
    }
}

