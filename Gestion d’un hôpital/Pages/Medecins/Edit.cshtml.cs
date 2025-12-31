using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Gestion_d_un_hôpital.Models;

namespace Gestion_d_un_hôpital.Pages.Medecins
{
    public class EditModel : PageModel
    {
        public MedecinInfo Medecin = new MedecinInfo();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string id = Request.Query["id"];

            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = "SELECT * FROM Medecins WHERE MedecinID=@id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);

                using SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    Medecin.MedecinID = rd.GetInt32(0);
                    Medecin.Nom = rd.GetString(1);
                    Medecin.Prenom = rd.GetString(2);
                    Medecin.Specialite = rd.GetString(3);
                    Medecin.Email = rd.GetString(4);
                    Medecin.Telephone = rd.GetString(5);
                    Medecin.Adresse = rd.GetString(6);
                    Medecin.DateEmbauche = rd.GetDateTime(7).ToString("yyyy-MM-dd");

                    // SALAIRE => decimal
                    Medecin.Salaire = rd.GetDecimal(8);

                    Medecin.Sexe = rd.GetString(9);
                    Medecin.Statut = rd.GetString(10);
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }

        public void OnPost()
        {
            Medecin.MedecinID = int.Parse(Request.Form["MedecinID"]);
            Medecin.Nom = Request.Form["Nom"];
            Medecin.Prenom = Request.Form["Prenom"];
            Medecin.Specialite = Request.Form["Specialite"];
            Medecin.Email = Request.Form["Email"];
            Medecin.Telephone = Request.Form["Telephone"];
            Medecin.Adresse = Request.Form["Adresse"];
            Medecin.DateEmbauche = Request.Form["DateEmbauche"];

            // SALAIRE => convert from form to decimal
            Medecin.Salaire = decimal.Parse(Request.Form["Salaire"]);

            Medecin.Sexe = Request.Form["Sexe"];
            Medecin.Statut = Request.Form["Statut"];

            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"UPDATE Medecins SET
                                Nom=@Nom, Prenom=@Prenom, Specialite=@Specialite,
                                Email=@Email, Telephone=@Telephone, Adresse=@Adresse,
                                DateEmbauche=@DateEmbauche, Salaire=@Salaire,
                                Sexe=@Sexe, Statut=@Statut
                                WHERE MedecinID=@MedecinID";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Nom", Medecin.Nom);
                cmd.Parameters.AddWithValue("@Prenom", Medecin.Prenom);
                cmd.Parameters.AddWithValue("@Specialite", Medecin.Specialite);
                cmd.Parameters.AddWithValue("@Email", Medecin.Email);
                cmd.Parameters.AddWithValue("@Telephone", Medecin.Telephone);
                cmd.Parameters.AddWithValue("@Adresse", Medecin.Adresse);
                cmd.Parameters.AddWithValue("@DateEmbauche", Medecin.DateEmbauche);

                // SALAIRE param => decimal
                cmd.Parameters.AddWithValue("@Salaire", Medecin.Salaire);

                cmd.Parameters.AddWithValue("@Sexe", Medecin.Sexe);
                cmd.Parameters.AddWithValue("@Statut", Medecin.Statut);
                cmd.Parameters.AddWithValue("@MedecinID", Medecin.MedecinID);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
                return;
            }

            successMessage = "Modification enregistrée !";
            Response.Redirect("/Medecins/Medecins");
        }
    }
}
