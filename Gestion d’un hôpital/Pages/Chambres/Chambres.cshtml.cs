using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Chambres
{
    public class ChambresModel : PageModel
    {
        public List<ChambreInfo> Chambres { get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"SELECT ChambreID, NumeroChambre, TypeChambre, Etage,
                                  Capacite, Statut, PrixParJour, Description
                           FROM Chambres";

            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                Chambres.Add(new ChambreInfo
                {
                    ChambreID = rd.GetInt32(0),
                    NumeroChambre = rd.GetString(1),
                    TypeChambre = rd.GetString(2),
                    Etage = rd.GetInt32(3),
                    Capacite = rd.GetInt32(4),
                    Statut = rd.GetString(5),
                    PrixParJour = rd.GetDecimal(6),
                    Description = rd.IsDBNull(7) ? "" : rd.GetString(7)
                });
            }
        }

        public class ChambreInfo
        {
            public int ChambreID { get; set; }
            public string NumeroChambre { get; set; }
            public string TypeChambre { get; set; }
            public int Etage { get; set; }
            public int Capacite { get; set; }
            public string Statut { get; set; }
            public decimal PrixParJour { get; set; }
            public string Description { get; set; }
        }
    }
}
