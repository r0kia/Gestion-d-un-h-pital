using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hôpital.Pages.RendezVous
{
    public class EditModel : PageModel
    {
        public RendezVousInfo rdvInfo = new RendezVousInfo();
        public List<PatientInfo> ListePatients = new List<PatientInfo>();
        public List<MedecinInfo> ListeMedecins = new List<MedecinInfo>();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string id = Request.Query["id"];
            string connectionString =
                "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                // ------------------------------
                // Charger Patients
                // ------------------------------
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

                // ------------------------------
                // Charger Médecins
                // ------------------------------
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

                // ------------------------------
                // Charger Rendez‑Vous
                // ------------------------------
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "SELECT * FROM RendezVous WHERE RendezVousID=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                rdvInfo.RendezVousID = rd.GetInt32(0);
                                rdvInfo.PatientID = rd.GetInt32(1);
                                rdvInfo.MedecinID = rd.GetInt32(2);

                                // 🔥 LA CORRECTION IMPORTANTE : format datetime-local
                                rdvInfo.DateRendezVous = rd.GetDateTime(3)
                                    .ToString("yyyy-MM-ddTHH:mm");

                                rdvInfo.Motif = rd.GetString(4);
                                rdvInfo.Statut = rd.GetString(5);
                                rdvInfo.Notes = rd.IsDBNull(6) ? "" : rd.GetString(6);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }

        public void OnPost()
        {
            string connectionString =
                "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                rdvInfo.RendezVousID = int.Parse(Request.Form["RendezVousID"]);
                rdvInfo.PatientID = int.Parse(Request.Form["PatientID"]);
                rdvInfo.MedecinID = int.Parse(Request.Form["MedecinID"]);
                rdvInfo.Motif = Request.Form["Motif"];
                rdvInfo.Statut = Request.Form["Statut"];
                rdvInfo.Notes = Request.Form["Notes"];

                // ⚠️ CONVERSION OBLIGATOIRE → DateTime
                DateTime date;
                if (!DateTime.TryParse(Request.Form["DateRendezVous"], out date))
                {
                    errorMessage = "Format de date invalide !";
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = @"UPDATE RendezVous
                                   SET PatientID=@PatientID,
                                       MedecinID=@MedecinID,
                                       DateRendezVous=@DateRendezVous,
                                       Motif=@Motif,
                                       Statut=@Statut,
                                       Notes=@Notes
                                   WHERE RendezVousID=@RendezVousID";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", rdvInfo.PatientID);
                        cmd.Parameters.AddWithValue("@MedecinID", rdvInfo.MedecinID);
                        cmd.Parameters.AddWithValue("@DateRendezVous", date); // ✔️ DATE PROPRE
                        cmd.Parameters.AddWithValue("@Motif", rdvInfo.Motif);
                        cmd.Parameters.AddWithValue("@Statut", rdvInfo.Statut);
                        cmd.Parameters.AddWithValue("@Notes", rdvInfo.Notes ?? "");
                        cmd.Parameters.AddWithValue("@RendezVousID", rdvInfo.RendezVousID);

                        cmd.ExecuteNonQuery();
                    }
                }

                successMessage = "Rendez‑vous modifié avec succès !";
                Response.Redirect("/RendezVous/RendezVous");
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }

        // ---------------------- CLASSES ----------------------

        public class RendezVousInfo
        {
            public int RendezVousID { get; set; }
            public int PatientID { get; set; }
            public int MedecinID { get; set; }
            public string DateRendezVous { get; set; }
            public string Motif { get; set; }
            public string Statut { get; set; }
            public string Notes { get; set; }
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
    }
}
