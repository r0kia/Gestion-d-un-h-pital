using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

namespace Gesthopital.Pages.Consultations
{
    public class EditModel : PageModel
    {
        public Consultation consultation = new Consultation();
        public List<Patient> Patients = new List<Patient>();
        public List<Medecin> Medecins = new List<Medecin>();
        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet(int id)
        {
            try
            {
                string connectionString = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Charger la consultation
                    string sql = "SELECT * FROM Consultations WHERE ConsultationID=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                consultation.ConsultationID = reader.GetInt32(0);
                                consultation.PatientID = reader.GetInt32(1);
                                consultation.MedecinID = reader.GetInt32(2);
                                consultation.DateConsultation = reader.GetDateTime(3);
                                consultation.Diagnostic = reader.GetString(4);
                                consultation.Traitement = reader.GetString(5);
                                consultation.Notes = reader.GetString(6);
                            }
                        }
                    }

                    // Charger les patients
                    string sqlP = "SELECT PatientID, Nom, Prenom FROM Patients";
                    using (SqlCommand cmd = new SqlCommand(sqlP, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                            Patients.Add(new Patient
                            {
                                PatientID = reader.GetInt32(0),
                                Nom = reader.GetString(1),
                                Prenom = reader.GetString(2)
                            });

                    // Charger les médecins
                    string sqlM = "SELECT MedecinID, Nom, Prenom FROM Medecins";
                    using (SqlCommand cmd = new SqlCommand(sqlM, connection))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                            Medecins.Add(new Medecin
                            {
                                MedecinID = reader.GetInt32(0),
                                Nom = reader.GetString(1),
                                Prenom = reader.GetString(2)
                            });
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        public IActionResult OnPost()
        {
            consultation.ConsultationID = int.Parse(Request.Form["ConsultationID"]);
            consultation.PatientID = int.Parse(Request.Form["PatientID"]);
            consultation.MedecinID = int.Parse(Request.Form["MedecinID"]);
            consultation.DateConsultation = DateTime.Parse(Request.Form["DateConsultation"]);
            consultation.Diagnostic = Request.Form["Diagnostic"];
            consultation.Traitement = Request.Form["Traitement"];
            consultation.Notes = Request.Form["Notes"];

            try
            {
                string connectionString = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"UPDATE Consultations SET 
                                    PatientID=@p,
                                    MedecinID=@m,
                                    DateConsultation=@d,
                                    Diagnostic=@diag,
                                    Traitement=@t,
                                    Notes=@n
                                   WHERE ConsultationID=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@p", consultation.PatientID);
                        cmd.Parameters.AddWithValue("@m", consultation.MedecinID);
                        cmd.Parameters.AddWithValue("@d", consultation.DateConsultation);
                        cmd.Parameters.AddWithValue("@diag", consultation.Diagnostic);
                        cmd.Parameters.AddWithValue("@t", consultation.Traitement);
                        cmd.Parameters.AddWithValue("@n", consultation.Notes);
                        cmd.Parameters.AddWithValue("@id", consultation.ConsultationID);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return Page();
            }

            return RedirectToPage("/Consultations/Consultations");
        }
    }

    public class Consultation
    {
        public int ConsultationID;
        public int PatientID;
        public int MedecinID;
        public DateTime DateConsultation;
        public string Diagnostic;
        public string Traitement;
        public string Notes;
    }

    public class Patient
    {
        public int PatientID;
        public string Nom;
        public string Prenom;
    }

    public class Medecin
    {
        public int MedecinID;
        public string Nom;
        public string Prenom;
    }
}
