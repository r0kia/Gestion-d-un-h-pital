using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hôpital.Pages.Medecins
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
            string Nom = Request.Form["Nom"];
            string Prenom = Request.Form["Prenom"];
            string Specialite = Request.Form["Specialite"];
            string Email = Request.Form["Email"];
            string Telephone = Request.Form["Telephone"];
            string Adresse = Request.Form["Adresse"];
            string DateEmbauche = Request.Form["DateEmbauche"];
            string Salaire = Request.Form["Salaire"];
            string Sexe = Request.Form["Sexe"];
            string Statut = Request.Form["Statut"];

            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"INSERT INTO Medecins 
                (Nom, Prenom, Specialite, Email, Telephone, Adresse, DateEmbauche, Salaire, Sexe, Statut)
                VALUES (@Nom, @Prenom, @Specialite, @Email, @Telephone, @Adresse, @DateEmbauche, @Salaire, @Sexe, @Statut)";

                using SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Nom", Nom);
                cmd.Parameters.AddWithValue("@Prenom", Prenom);
                cmd.Parameters.AddWithValue("@Specialite", Specialite);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Telephone", Telephone);
                cmd.Parameters.AddWithValue("@Adresse", Adresse);
                cmd.Parameters.AddWithValue("@DateEmbauche", DateEmbauche);
                cmd.Parameters.AddWithValue("@Salaire", string.IsNullOrEmpty(Salaire) ? (object)DBNull.Value : Convert.ToDecimal(Salaire));
                cmd.Parameters.AddWithValue("@Sexe", Sexe);
                cmd.Parameters.AddWithValue("@Statut", Statut);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
                return;
            }

            successMessage = "Médecin ajouté avec succès !";
            Response.Redirect("/Medecins/Medecins");
        }
    }
}
