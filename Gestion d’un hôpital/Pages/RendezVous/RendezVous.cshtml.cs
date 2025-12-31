using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.RendezVous
{
    public class RendezVousModel : PageModel
    {
        public List<RendezVousInfo> ListeRendezVous { get; set; } = new List<RendezVousInfo>();

        public void OnGet()
        {
            try
            {
                string connectionString = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"
                        SELECT R.RendezVousID, 
                               P.Nom + ' ' + P.Prenom AS Patient,
                               M.Nom + ' ' + M.Prenom AS Medecin,
                               R.DateRendezVous,
                               R.Motif,
                               R.Statut
                        FROM RendezVous R
                        JOIN Patients P ON R.PatientID = P.PatientID
                        JOIN Medecins M ON R.MedecinID = M.MedecinID
                        ORDER BY R.DateRendezVous DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                RendezVousInfo r = new RendezVousInfo
                                {
                                    RendezVousID = rd.GetInt32(0),
                                    Patient = rd.GetString(1),
                                    Medecin = rd.GetString(2),
                                    DateRendezVous = rd.GetDateTime(3),
                                    Motif = rd.GetString(4),
                                    Statut = rd.GetString(5)
                                };
                                ListeRendezVous.Add(r);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("ERREUR SQL : " + ex.Message);
            }
        }

        public class RendezVousInfo
        {
            public int RendezVousID { get; set; }
            public string Patient { get; set; }
            public string Medecin { get; set; }
            public DateTime DateRendezVous { get; set; }
            public string Motif { get; set; }
            public string Statut { get; set; }
        }
    }
}
