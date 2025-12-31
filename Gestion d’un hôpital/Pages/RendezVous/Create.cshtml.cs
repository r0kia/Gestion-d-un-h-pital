using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hôpital.Pages.RendezVous
{
    public class CreateModel : PageModel
    {
        public List<PatientInfo> ListePatients = new List<PatientInfo>();
        public List<MedecinInfo> ListeMedecins = new List<MedecinInfo>();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string connectionString =
                "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            // --- Charger les patients ---
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT PatientID, Nom, Prenom FROM Patients";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ListePatients.Add(new PatientInfo
                        {
                            PatientID = rd.GetInt32(0),
                            Nom = rd.GetString(1),
                            Prenom = rd.GetString(2)
                        });
                    }
                }
            }

            // --- Charger les médecins ---
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string sql = "SELECT MedecinID, Nom, Prenom FROM Medecins";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        ListeMedecins.Add(new MedecinInfo
                        {
                            MedecinID = rd.GetInt32(0),
                            Nom = rd.GetString(1),
                            Prenom = rd.GetString(2)
                        });
                    }
                }
            }
        }

        public void OnPost()
        {
            int PatientID = int.Parse(Request.Form["PatientID"]);
            int MedecinID = int.Parse(Request.Form["MedecinID"]);
            string DateRendezVousStr = Request.Form["DateRendezVous"];
            string Motif = Request.Form["Motif"];
            string Statut = Request.Form["Statut"];
            string Notes = Request.Form["Notes"];

            // --- Vérifier les champs ---
            if (string.IsNullOrEmpty(Motif) || string.IsNullOrEmpty(DateRendezVousStr))
            {
                errorMessage = "Tous les champs obligatoires doivent être remplis.";
                return;
            }

            // --- Convertir la date ---
            DateTime DateRendezVous;
            if (!DateTime.TryParse(DateRendezVousStr, out DateRendezVous))
            {
                errorMessage = "Format de date invalide.";
                return;
            }

            try
            {
                string connectionString =
                    "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"INSERT INTO RendezVous
                                   (PatientID, MedecinID, DateRendezVous, Motif, Statut, Notes)
                                   VALUES (@PatientID, @MedecinID, @DateRendezVous, @Motif, @Statut, @Notes)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", PatientID);
                        cmd.Parameters.AddWithValue("@MedecinID", MedecinID);
                        cmd.Parameters.AddWithValue("@DateRendezVous", DateRendezVous);
                        cmd.Parameters.AddWithValue("@Motif", Motif);
                        cmd.Parameters.AddWithValue("@Statut", Statut);
                        cmd.Parameters.AddWithValue("@Notes", Notes ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }

                successMessage = "Rendez‑Vous ajouté avec succès !";
                Response.Redirect("/RendezVous/RendezVous");
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }

        // --- Petites classes ---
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
    }
}
