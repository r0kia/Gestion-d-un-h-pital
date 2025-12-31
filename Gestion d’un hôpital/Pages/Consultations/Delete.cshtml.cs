using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gesthopital.Pages.Consultations
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int ConsultationID { get; set; }

        public string PatientNom { get; set; }
        public string MedecinNom { get; set; }
        public DateTime DateConsultation { get; set; }

        public void OnGet(int id)
        {
            ConsultationID = id;

            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"
                SELECT 
                    P.Nom + ' ' + P.Prenom AS Patient,
                    M.Nom + ' ' + M.Prenom AS Medecin,
                    C.DateConsultation
                FROM Consultations C
                JOIN Patients P ON C.PatientID = P.PatientID
                JOIN Medecins M ON C.MedecinID = M.MedecinID
                WHERE C.ConsultationID = @id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                PatientNom = rd.GetString(0);
                MedecinNom = rd.GetString(1);
                DateConsultation = rd.GetDateTime(2);
            }
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Consultations WHERE ConsultationID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", ConsultationID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Consultations/Consultations");
        }
    }
}
