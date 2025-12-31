using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Gestion_d_un_hôpital.Models;

namespace Gestion_d_un_hôpital.Pages.Patients
{
    public class EditModel : PageModel
    {
        public PatientInfo patientInfo = new PatientInfo();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
            string id = Request.Query["id"];

            try
            {
                string connectionString = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = "SELECT * FROM Patients WHERE PatientID=@id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            patientInfo.PatientsID = rd.GetInt32(0);
                            patientInfo.Nom = rd.GetString(1);
                            patientInfo.Prenom = rd.GetString(2);
                            patientInfo.DateNaissance = rd.GetDateTime(3).ToString("yyyy-MM-dd");
                            patientInfo.Sexe = rd.GetString(4);
                            patientInfo.Telephone = rd.GetString(5);
                            patientInfo.Adresse = rd.GetString(6);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }

        public void OnPost()
        {
            // Récupération des données du formulaire
            patientInfo.PatientsID = int.Parse(Request.Form["PatientsID"]);
            patientInfo.Nom = Request.Form["Nom"];
            patientInfo.Prenom = Request.Form["Prenom"];
            patientInfo.DateNaissance = Request.Form["DateNaissance"];
            patientInfo.Sexe = Request.Form["Sexe"];
            patientInfo.Telephone = Request.Form["Telephone"];
            patientInfo.Adresse = Request.Form["Adresse"];

            try
            {
                string connectionString = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string sql = @"UPDATE Patients
                                   SET Nom=@Nom, Prenom=@Prenom, DateNaissance=@DateNaissance,
                                       Sexe=@Sexe, Telephone=@Telephone, Adresse=@Adresse
                                   WHERE PatientID=@PatientID";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Nom", patientInfo.Nom);
                        cmd.Parameters.AddWithValue("@Prenom", patientInfo.Prenom);
                        cmd.Parameters.AddWithValue("@DateNaissance", patientInfo.DateNaissance);
                        cmd.Parameters.AddWithValue("@Sexe", patientInfo.Sexe);
                        cmd.Parameters.AddWithValue("@Telephone", patientInfo.Telephone);
                        cmd.Parameters.AddWithValue("@Adresse", patientInfo.Adresse);
                        cmd.Parameters.AddWithValue("@PatientID", patientInfo.PatientsID);

                        cmd.ExecuteNonQuery();
                    }
                }

                successMessage = "Modification enregistrée !";
                Response.Redirect("/Patients/Patients");
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }
    }
}
