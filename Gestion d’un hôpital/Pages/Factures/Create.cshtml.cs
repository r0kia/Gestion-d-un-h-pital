using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Factures
{
    public class CreateModel : PageModel
    {
        public List<Patient> Patients { get; set; } = new();
        public List<Consultation> Consultations { get; set; } = new();

        [BindProperty]
        public Facture Factures{ get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            // Patients
            var cmdP = new SqlCommand("SELECT PatientID, Nom, Prenom FROM Patients", con);
            var rdP = cmdP.ExecuteReader();
            while (rdP.Read())
            {
                Patients.Add(new Patient
                {
                    PatientID = rdP.GetInt32(0),
                    Nom = rdP.GetString(1),
                    Prenom = rdP.GetString(2)
                });
            }
            rdP.Close();

            // Consultations
            var cmdC = new SqlCommand("SELECT ConsultationID FROM Consultations", con);
            var rdC = cmdC.ExecuteReader();
            while (rdC.Read())
            {
                Consultations.Add(new Consultation
                {
                    ConsultationID = rdC.GetInt32(0)
                });
            }
        }

        public IActionResult OnPost()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"INSERT INTO Factures
                (PatientID, ConsultationID, DateFacture, MontantTotal, ModePaiement)
                VALUES (@p, @c, @d, @m, @mp)";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@p", Factures.PatientID);
            cmd.Parameters.AddWithValue("@c", (object?)Factures.ConsultationID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@d", Factures.DateFacture);
            cmd.Parameters.AddWithValue("@m", Factures.MontantTotal);
            cmd.Parameters.AddWithValue("@mp", Factures.ModePaiement ?? "");

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Factures/Factures");
        }

        // Classes simples
        public class Patient
        {
            public int PatientID { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }
        }

        public class Consultation
        {
            public int ConsultationID { get; set; }
        }

        public class Facture
        {
            public int PatientID { get; set; }
            public int? ConsultationID { get; set; }
            public DateTime DateFacture { get; set; } = DateTime.Now;
            public decimal MontantTotal { get; set; }
            public string? ModePaiement { get; set; }
        }
    }
}
