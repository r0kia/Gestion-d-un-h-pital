using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Gestion_d_un_hôpital.Models;
using Microsoft.Data.SqlClient;   // ✔️ pour SQL Server

namespace Gestion_d_un_hôpital.Pages.Patients
{
    public class CreateModel : PageModel
    {
        public PatientInfo patientInfo = new PatientInfo();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            patientInfo.Nom = Request.Form["Nom"];
            patientInfo.Prenom = Request.Form["Prenom"];
            patientInfo.Telephone = Request.Form["Telephone"];
            patientInfo.Adresse = Request.Form["Adresse"];
            patientInfo.Sexe = Request.Form["Sexe"];
            patientInfo.DateNaissance = Request.Form["DateNaissance"];

            if (patientInfo.Nom.Length == 0 ||
                patientInfo.Prenom.Length == 0 ||
                patientInfo.Telephone.Length == 0 ||
                patientInfo.Adresse.Length == 0)
            {
                errorMessage = "Tous les champs sont obligatoires";
                return;
            }

            // ✔️ Insertion SQL Server
            try
            {
                string connectionString =
                    "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string sql = @"INSERT INTO Patients
                                   (Nom, Prenom, DateNaissance, Sexe, Telephone, Adresse, DateInscription)
                                   VALUES (@Nom, @Prenom, @DateNaissance, @Sexe, @Telephone, @Adresse, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Nom", patientInfo.Nom);
                        cmd.Parameters.AddWithValue("@Prenom", patientInfo.Prenom);
                        cmd.Parameters.AddWithValue("@DateNaissance", patientInfo.DateNaissance);
                        cmd.Parameters.AddWithValue("@Sexe", patientInfo.Sexe);
                        cmd.Parameters.AddWithValue("@Telephone", patientInfo.Telephone);
                        cmd.Parameters.AddWithValue("@Adresse", patientInfo.Adresse);

                        cmd.ExecuteNonQuery();
                    }
                }

                successMessage = "Patient ajouté avec succès !";
                Response.Redirect("/Patients/Patients");
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur : " + ex.Message;
            }
        }
    }
}
