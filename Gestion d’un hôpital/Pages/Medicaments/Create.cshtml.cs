using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;

namespace Gestion_d_un_hôpital.Pages.Medicaments
{
    public class CreateModel : PageModel
    {
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            string NomMedicament = Request.Form["NomMedicament"];
            string Prix = Request.Form["Prix"];
            string Stock = Request.Form["Stock"];
            string DateExpiration = Request.Form["DateExpiration"];
            string Statut = Request.Form["Statut"];

            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"INSERT INTO Medicaments
                (NomMedicament, Prix, Stock, DateExpiration, Statut)
                VALUES (@NomMedicament, @Prix, @Stock, @DateExpiration, @Statut)";

                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@NomMedicament", NomMedicament);
                cmd.Parameters.AddWithValue("@Prix", Convert.ToDecimal(Prix));
                cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(Stock));
                cmd.Parameters.AddWithValue("@DateExpiration",
                    string.IsNullOrEmpty(DateExpiration) ? (object)DBNull.Value : DateExpiration);
                cmd.Parameters.AddWithValue("@Statut",
                    string.IsNullOrEmpty(Statut) ? "Disponible" : Statut);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
                return;
            }

            successMessage = "Médicament ajouté avec succès !";
            Response.Redirect("/Medicaments/Medicaments");
        }
    }
}
