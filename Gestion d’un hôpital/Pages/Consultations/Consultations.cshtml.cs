using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Consultations
{
    public class ConsultationsModel : PageModel
    {
        public List<ConsultationInfo> ListeConsultations { get; set; } = new();

        public void OnGet()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"
                SELECT 
                    C.ConsultationID,
                    P.Nom + ' ' + P.Prenom AS PatientNom,
                    M.Nom + ' ' + M.Prenom AS MedecinNom,
                    C.DateConsultation,
                    C.Diagnostic,
                    C.Traitement,
                    C.Notes
                FROM Consultations C
                INNER JOIN Patients P ON C.PatientID = P.PatientID
                INNER JOIN Medecins M ON C.MedecinID = M.MedecinID
                ORDER BY C.DateConsultation DESC";

            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                ListeConsultations.Add(new ConsultationInfo
                {
                    ConsultationID = rd.GetInt32(0),
                    PatientNom = rd.GetString(1),
                    MedecinNom = rd.GetString(2),
                    DateConsultation = rd.GetDateTime(3),
                    Diagnostic = rd.IsDBNull(4) ? "" : rd.GetString(4),
                    Traitement = rd.IsDBNull(5) ? "" : rd.GetString(5),
                    Notes = rd.IsDBNull(6) ? "" : rd.GetString(6)
                });
            }
        }

        public class ConsultationInfo
        {
            public int ConsultationID { get; set; }
            public string PatientNom { get; set; }
            public string MedecinNom { get; set; }
            public DateTime DateConsultation { get; set; }
            public string Diagnostic { get; set; }
            public string Traitement { get; set; }
            public string Notes { get; set; }
        }
    }
}
