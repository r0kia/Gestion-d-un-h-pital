using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Ordonnances
{
    public class CreateModel : PageModel
    {
        public List<Patient> Patients { get; set; } = new();
        public List<Medicament> Medicaments { get; set; } = new();

        [BindProperty]
        public OrdonnanceData Ordonnance { get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet()
        {
            LoadData();
        }

        private void LoadData()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            // Patients
            var cmdP = new SqlCommand("SELECT PatientID, Nom, Prenom FROM Patients", con);
            using var rdP = cmdP.ExecuteReader();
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

            // Medicaments
            var cmdM = new SqlCommand("SELECT MedicamentID, NomMedicament FROM Medicaments", con);
            using var rdM = cmdM.ExecuteReader();
            while (rdM.Read())
            {
                Medicaments.Add(new Medicament
                {
                    MedicamentID = rdM.GetInt32(0),
                    NomMedicament = rdM.GetString(1)
                });
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadData();
                return Page();
            }

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            // 🔹 récupérer la dernière consultation
            var cmdC = new SqlCommand(
                @"SELECT TOP 1 ConsultationID 
                  FROM Consultations 
                  WHERE PatientID = @pid 
                  ORDER BY DateConsultation DESC", con);

            cmdC.Parameters.AddWithValue("@pid", Ordonnance.PatientID);

            var result = cmdC.ExecuteScalar();
            if (result == null)
            {
                ModelState.AddModelError("", "Ce patient n’a aucune consultation.");
                LoadData();
                return Page();
            }

            int consultationID = (int)result;

            // 🔹 insertion ordonnance
            string sql = @"INSERT INTO Ordonnances
                (ConsultationID, MedicamentID, Quantite, Posologie, DureeTraitement, DateOrdonnance)
                VALUES (@c, @m, @q, @p, @d, @date)";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@c", consultationID);
            cmd.Parameters.AddWithValue("@m", Ordonnance.MedicamentID);
            cmd.Parameters.AddWithValue("@q", Ordonnance.Quantite);
            cmd.Parameters.AddWithValue("@p", Ordonnance.Posologie);
            cmd.Parameters.AddWithValue("@d", Ordonnance.DureeTraitement ?? "");
            cmd.Parameters.AddWithValue("@date", Ordonnance.DateOrdonnance);

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Ordonnances/Ordonnances");
        }

        // ===== Classes =====
        public class Patient
        {
            public int PatientID { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }
        }

        public class Medicament
        {
            public int MedicamentID { get; set; }
            public string NomMedicament { get; set; }
        }

        public class OrdonnanceData
        {
            public int PatientID { get; set; }
            public int MedicamentID { get; set; }
            public int Quantite { get; set; }
            public string Posologie { get; set; }
            public string? DureeTraitement { get; set; }
            public DateTime DateOrdonnance { get; set; } = DateTime.Today;
        }
    }
}
