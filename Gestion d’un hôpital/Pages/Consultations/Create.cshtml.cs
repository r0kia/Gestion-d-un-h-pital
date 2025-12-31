using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Consultations
{
    public class CreateModel : PageModel
    {
        public List<PatientInfo> Patients { get; set; } = new List<PatientInfo>();
        public List<MedecinInfo> Medecins { get; set; } = new List<MedecinInfo>();

        [BindProperty]
        public ConsultationInfo Consultation { get; set; }

        public void OnGet()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Charger Patients
                string sqlPatients = "SELECT PatientID, Nom, Prenom FROM Patients";
                using (SqlCommand cmd = new SqlCommand(sqlPatients, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        Patients.Add(new PatientInfo
                        {
                            PatientID = rd.GetInt32(0),
                            Nom = rd.GetString(1),
                            Prenom = rd.GetString(2)
                        });
                    }
                }

                // Charger Médecins
                string sqlMed = "SELECT MedecinID, Nom, Prenom FROM Medecins";
                using (SqlCommand cmd = new SqlCommand(sqlMed, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        Medecins.Add(new MedecinInfo
                        {
                            MedecinID = rd.GetInt32(0),
                            Nom = rd.GetString(1),
                            Prenom = rd.GetString(2)
                        });
                    }
                }
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string sql = @"INSERT INTO Consultations 
                (PatientID, MedecinID, DateConsultation, Diagnostic, Traitement, Notes)
                VALUES (@pid, @mid, @date, @diag, @trait, @notes)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@pid", Consultation.PatientID);
                    cmd.Parameters.AddWithValue("@mid", Consultation.MedecinID);
                    cmd.Parameters.AddWithValue("@date", Consultation.DateConsultation);
                    cmd.Parameters.AddWithValue("@diag", Consultation.Diagnostic);
                    cmd.Parameters.AddWithValue("@trait", Consultation.Traitement);
                    cmd.Parameters.AddWithValue("@notes", Consultation.Notes);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Consultations/Consultations");
        }

        public class PatientInfo
        {
            public int PatientID { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }
        }

        public class MedecinInfo
        {
            public int MedecinID { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }
        }

        public class ConsultationInfo
        {
            public int PatientID { get; set; }
            public int MedecinID { get; set; }
            public DateTime DateConsultation { get; set; }
            public string Diagnostic { get; set; }
            public string Traitement { get; set; }
            public string Notes { get; set; }
        }
    }
}
