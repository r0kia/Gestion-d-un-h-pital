using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Factures
{
    public class FacturesModel : PageModel
    {
        public List<FactureInfo> ListeFactures { get; set; } = new();

        public void OnGet()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"
                SELECT F.FactureID,
                       P.Nom + ' ' + P.Prenom AS Patient,
                       F.DateFacture,
                       F.MontantTotal,
                       F.ModePaiement,
                       F.Statut
                FROM Factures F
                JOIN Patients P ON F.PatientID = P.PatientID
            ";

            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                ListeFactures.Add(new FactureInfo
                {
                    FactureID = rd.GetInt32(0),
                    Patient = rd.GetString(1),
                    DateFacture = rd.GetDateTime(2),
                    MontantTotal = rd.GetDecimal(3),
                    ModePaiement = rd.IsDBNull(4) ? "" : rd.GetString(4),
                    Statut = rd.GetString(5)
                });
            }
        }

        public class FactureInfo
        {
            public int FactureID { get; set; }
            public string Patient { get; set; }
            public DateTime DateFacture { get; set; }
            public decimal MontantTotal { get; set; }
            public string ModePaiement { get; set; }
            public string Statut { get; set; }
        }
    }
}
