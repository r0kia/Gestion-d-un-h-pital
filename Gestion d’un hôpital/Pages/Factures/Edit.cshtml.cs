using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Factures
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Facture Facture { get; set; } = new Facture();

        public void OnGet(int id)
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Factures WHERE FactureID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Facture.FactureID = rd.GetInt32(0);
                Facture.PatientID = rd.GetInt32(1);
                Facture.ConsultationID = rd.IsDBNull(2) ? null : rd.GetInt32(2);
                Facture.DateFacture = rd.GetDateTime(3);
                Facture.MontantTotal = rd.GetDecimal(4);
                Facture.ModePaiement = rd.GetString(5);
                Facture.Statut = rd.GetString(6);
            }
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"UPDATE Factures SET
                           DateFacture=@date,
                           MontantTotal=@montant,
                           ModePaiement=@mode,
                           Statut=@statut
                           WHERE FactureID=@id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@date", Facture.DateFacture);
            cmd.Parameters.AddWithValue("@montant", Facture.MontantTotal);
            cmd.Parameters.AddWithValue("@mode", Facture.ModePaiement ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@statut", Facture.Statut);
            cmd.Parameters.AddWithValue("@id", Facture.FactureID);

            cmd.ExecuteNonQuery();

            return RedirectToPage("/Factures/Factures");
        }
    }

    public class Facture
    {
        public int FactureID { get; set; }
        public int PatientID { get; set; }
        public int? ConsultationID { get; set; }
        public DateTime DateFacture { get; set; }
        public decimal MontantTotal { get; set; }
        public string ModePaiement { get; set; }
        public string Statut { get; set; }
    }
}
