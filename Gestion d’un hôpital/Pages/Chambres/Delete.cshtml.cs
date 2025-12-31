using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Chambres
{
    public class DeleteModel : PageModel
    {
        public ChambreInfo Chambre { get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet(int id)
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Chambres WHERE ChambreID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Chambre.ChambreID = rd.GetInt32(0);
                Chambre.NumeroChambre = rd.GetString(1);
                Chambre.TypeChambre = rd.GetString(2);
                Chambre.Etage = rd.GetInt32(3);
                Chambre.Capacite = rd.GetInt32(4);
                Chambre.Statut = rd.GetString(5);
                Chambre.PrixParJour = rd.GetDecimal(6);
                Chambre.Description = rd.IsDBNull(7) ? "" : rd.GetString(7);
            }
        }

        public IActionResult OnPost(int id)
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Chambres WHERE ChambreID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Chambres/Chambres");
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
