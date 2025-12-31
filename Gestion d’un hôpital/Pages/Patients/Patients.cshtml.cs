using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Patients

{
    public class PatientsModel : PageModel
    {
        public List<PatientInfo> ListePatients { get; set; } = new List<PatientInfo>();

        public void OnGet()
        {
            try
            {
                string connectionString ="Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";





                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "SELECT * FROM Patients";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                PatientInfo patient = new PatientInfo
                                {
                                    PatientID = rd.GetInt32(0),
                                    Nom = rd.GetString(1),
                                    Prenom = rd.GetString(2),
                                    DateNaissance = rd.GetDateTime(3),
                                    Sexe = rd.GetString(4),
                                    Telephone = rd.GetString(5),
                                    Adresse = rd.GetString(6),
                                    DateInscription = rd.GetDateTime(7)
                                };

                                ListePatients.Add(patient);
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

        public class PatientInfo
        {
            public int PatientID { get; set; }
            public string Nom { get; set; }
            public string Prenom { get; set; }
            public DateTime DateNaissance { get; set; }
            public string Sexe { get; set; }
            public string Telephone { get; set; }
            public string Adresse { get; set; }
            public DateTime DateInscription { get; set; }
        }
    }
}
