using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Ordonnances
{
    public class DeleteModel : PageModel
    {
        public OrdonnanceInfo Ordonnance { get; set; } = new();

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public IActionResult OnGet(int id)
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"
                SELECT o.OrdonnanceID, o.DateOrdonnance, o.Quantite, o.Posologie,
                       p.Nom, p.Prenom, m.NomMedicament
                FROM Ordonnances o
                JOIN Consultations c ON o.ConsultationID = c.ConsultationID
                JOIN Patients p ON c.PatientID = p.PatientID
                JOIN Medicaments m ON o.MedicamentID = m.MedicamentID
                WHERE o.OrdonnanceID = @id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (!rd.Read())
                return RedirectToPage("/Ordonnances/Ordonnances");

            Ordonnance = new OrdonnanceInfo
            {
                OrdonnanceID = rd.GetInt32(0),
                DateOrdonnance = rd.GetDateTime(1),
                Quantite = rd.GetInt32(2),
                Posologie = rd.GetString(3),
                PatientNom = rd.GetString(4) + " " + rd.GetString(5),
                MedicamentNom = rd.GetString(6)
            };

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Ordonnances WHERE OrdonnanceID = @id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Ordonnances/Ordonnances");
        }

        public class OrdonnanceInfo
        {
            public int OrdonnanceID { get; set; }
            public string PatientNom { get; set; }
            public string MedicamentNom { get; set; }
            public int Quantite { get; set; }
            public string Posologie { get; set; }
            public DateTime DateOrdonnance { get; set; }
        }
    }
}
