using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Ordonnances
{
    public class EditModel : PageModel
    {
        public List<Patient> Patients { get; set; } = new();
        public List<Medicament> Medicaments { get; set; } = new();

        [BindProperty]
        public OrdonnanceData Ordonnance { get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet(int id)
        {
            LoadLists();

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"SELECT o.OrdonnanceID, c.PatientID, o.MedicamentID,
                                  o.Quantite, o.Posologie, o.DureeTraitement, o.DateOrdonnance
                           FROM Ordonnances o
                           JOIN Consultations c ON o.ConsultationID = c.ConsultationID
                           WHERE o.OrdonnanceID = @id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Ordonnance.OrdonnanceID = rd.GetInt32(0);
                Ordonnance.PatientID = rd.GetInt32(1);
                Ordonnance.MedicamentID = rd.GetInt32(2);
                Ordonnance.Quantite = rd.GetInt32(3);
                Ordonnance.Posologie = rd.GetString(4);
                Ordonnance.DureeTraitement = rd.IsDBNull(5) ? "" : rd.GetString(5);
                Ordonnance.DateOrdonnance = rd.GetDateTime(6);
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadLists();
                return Page();
            }

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"UPDATE Ordonnances
                           SET MedicamentID=@m,
                               Quantite=@q,
                               Posologie=@p,
                               DureeTraitement=@d,
                               DateOrdonnance=@date
                           WHERE OrdonnanceID=@id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@m", Ordonnance.MedicamentID);
            cmd.Parameters.AddWithValue("@q", Ordonnance.Quantite);
            cmd.Parameters.AddWithValue("@p", Ordonnance.Posologie);
            cmd.Parameters.AddWithValue("@d", Ordonnance.DureeTraitement ?? "");
            cmd.Parameters.AddWithValue("@date", Ordonnance.DateOrdonnance);
            cmd.Parameters.AddWithValue("@id", Ordonnance.OrdonnanceID);

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Ordonnances/Ordonnances");
        }

        private void LoadLists()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            // Patients
            using var cmdP = new SqlCommand("SELECT PatientID, Nom, Prenom FROM Patients", con);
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
            using var cmdM = new SqlCommand("SELECT MedicamentID, NomMedicament FROM Medicaments", con);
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
            public int OrdonnanceID { get; set; }
            public int PatientID { get; set; }
            public int MedicamentID { get; set; }
            public int Quantite { get; set; }
            public string Posologie { get; set; }
            public string? DureeTraitement { get; set; }
            public DateTime DateOrdonnance { get; set; }
        }
    }
}
