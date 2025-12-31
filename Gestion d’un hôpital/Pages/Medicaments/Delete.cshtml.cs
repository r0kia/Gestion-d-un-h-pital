using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;

namespace Gestion_d_un_hôpital.Pages.Medicaments
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int MedicamentID { get; set; }

        public string NomMedicament { get; set; }
        public decimal Prix { get; set; }
        public int Stock { get; set; }

        string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

        public void OnGet(int id)
        {
            MedicamentID = id;

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"SELECT NomMedicament, Prix, Stock 
                           FROM Medicaments 
                           WHERE MedicamentID = @id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                NomMedicament = rd.GetString(0);
                Prix = rd.GetDecimal(1);
                Stock = rd.GetInt32(2);
            }
        }

        public IActionResult OnPost()
        {
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Medicaments WHERE MedicamentID = @id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", MedicamentID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Medicaments/Medicaments");
        }
    }
}
