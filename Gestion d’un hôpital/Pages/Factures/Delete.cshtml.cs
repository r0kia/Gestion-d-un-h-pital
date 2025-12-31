using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gesthopital.Pages.Factures
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int FactureID { get; set; }

        public string PatientNom { get; set; }
        public DateTime DateFacture { get; set; }
        public decimal MontantTotal { get; set; }

        public void OnGet(int id)
        {
            FactureID = id;

            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"
                SELECT 
                    P.Nom + ' ' + P.Prenom AS Patient,
                    F.DateFacture,
                    F.MontantTotal
                FROM Factures F
                JOIN Patients P ON F.PatientID = P.PatientID
                WHERE F.FactureID = @id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                PatientNom = rd.GetString(0);
                DateFacture = rd.GetDateTime(1);
                MontantTotal = rd.GetDecimal(2);
            }
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Factures WHERE FactureID = @id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", FactureID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Factures/Factures");
        }
    }
}
