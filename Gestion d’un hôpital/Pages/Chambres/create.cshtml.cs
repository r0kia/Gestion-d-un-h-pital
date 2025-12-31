using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Chambres
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public ChambreInfo Chambre { get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"INSERT INTO Chambres
                (NumeroChambre, TypeChambre, Etage, Capacite, Statut, PrixParJour, Description)
                VALUES
                (@num, @type, @etage, @cap, @statut, @prix, @desc)";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@num", Chambre.NumeroChambre);
            cmd.Parameters.AddWithValue("@type", Chambre.TypeChambre);
            cmd.Parameters.AddWithValue("@etage", Chambre.Etage);
            cmd.Parameters.AddWithValue("@cap", Chambre.Capacite);
            cmd.Parameters.AddWithValue("@statut", Chambre.Statut);
            cmd.Parameters.AddWithValue("@prix", Chambre.PrixParJour);
            cmd.Parameters.AddWithValue("@desc", (object?)Chambre.Description ?? DBNull.Value);

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Chambres/Chambres");
        }

        public class ChambreInfo
        {
            public string NumeroChambre { get; set; }
            public string TypeChambre { get; set; }
            public int Etage { get; set; }
            public int Capacite { get; set; }
            public string Statut { get; set; }
            public decimal PrixParJour { get; set; }
            public string? Description { get; set; }
        }
    }
}
