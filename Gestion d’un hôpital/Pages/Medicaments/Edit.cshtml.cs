using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;

namespace Gestion_d_un_hôpital.Pages.Medicaments
{
    public class EditModel : PageModel
    {
        public string errorMessage = "";

        public MedicamentInfo Medicament = new MedicamentInfo();

        public void OnGet(int id)
        {
            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";
                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = "SELECT * FROM Medicaments WHERE MedicamentID=@id";
                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);

                using SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    Medicament.MedicamentID = rd.GetInt32(0);
                    Medicament.NomMedicament = rd.GetString(1);
                    Medicament.Prix = rd.GetDecimal(2);
                    Medicament.Stock = rd.GetInt32(3);
                    Medicament.DateExpiration = rd.IsDBNull(4) ? null : rd.GetDateTime(4);
                    Medicament.Statut = rd.GetString(5);
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                string MedicamentID = Request.Form["MedicamentID"];
                string NomMedicament = Request.Form["NomMedicament"];
                string Prix = Request.Form["Prix"];
                string Stock = Request.Form["Stock"];
                string DateExpiration = Request.Form["DateExpiration"];
                string Statut = Request.Form["Statut"];

                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";
                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"UPDATE Medicaments
                               SET NomMedicament=@NomMedicament,
                                   Prix=@Prix,
                                   Stock=@Stock,
                                   DateExpiration=@DateExpiration,
                                   Statut=@Statut
                               WHERE MedicamentID=@MedicamentID";

                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@NomMedicament", NomMedicament);
                cmd.Parameters.AddWithValue("@Prix", Convert.ToDecimal(Prix));
                cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(Stock));
                cmd.Parameters.AddWithValue("@DateExpiration",
                    string.IsNullOrEmpty(DateExpiration) ? (object)DBNull.Value : DateExpiration);
                cmd.Parameters.AddWithValue("@Statut", Statut);
                cmd.Parameters.AddWithValue("@MedicamentID", MedicamentID);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return Page();
            }

            return RedirectToPage("/Medicaments/Medicaments");
        }
    }

    public class MedicamentInfo
    {
        public int MedicamentID;
        public string NomMedicament;
        public decimal Prix;
        public int Stock;
        public DateTime? DateExpiration;
        public string Statut;
    }
}
