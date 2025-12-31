using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hôpital.Pages.Patients
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int PatientID { get; set; }

        public void OnGet(int id)
        {
            PatientID = id; // On garde l'id pour confirmation
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Patients WHERE PatientID=@id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", PatientID);

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Patients/Patients");
        }
    }
}
