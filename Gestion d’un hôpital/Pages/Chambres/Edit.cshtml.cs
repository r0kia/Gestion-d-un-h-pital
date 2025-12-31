using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Chambres
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Chambre Chambre { get; set; } = new();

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

        // ✅ UN SEUL OnPost
        public IActionResult OnPost()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"UPDATE Chambres SET
                           NumeroChambre=@num,
                           TypeChambre=@type,
                           Etage=@etage,
                           Capacite=@cap,
                           Statut=@stat,
                           PrixParJour=@prix,
                           Description=@desc
                           WHERE ChambreID=@id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@num", Chambre.NumeroChambre);
            cmd.Parameters.AddWithValue("@type", Chambre.TypeChambre);
            cmd.Parameters.AddWithValue("@etage", Chambre.Etage);
            cmd.Parameters.AddWithValue("@cap", Chambre.Capacite);
            cmd.Parameters.AddWithValue("@stat", Chambre.Statut);
            cmd.Parameters.AddWithValue("@prix", Chambre.PrixParJour);
            cmd.Parameters.AddWithValue("@desc", Chambre.Description ?? "");
            cmd.Parameters.AddWithValue("@id", Chambre.ChambreID);

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Chambres/Chambres");
        }
    }

    // ✔️ Classe Chambre
    public class Chambre
    {
        public int ChambreID { get; set; }
        public string NumeroChambre { get; set; }
        public string TypeChambre { get; set; }
        public int Etage { get; set; }
        public int Capacite { get; set; }
        public string Statut { get; set; }
        public decimal PrixParJour { get; set; }
        public string? Description { get; set; }
    }
}
