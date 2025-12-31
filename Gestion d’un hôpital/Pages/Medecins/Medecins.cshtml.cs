using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Gestion_d_un_hôpital.Pages.Medecins
{
    public class MedecinsModel : PageModel
    {
        public List<MedecinInfo> listMedecins = new List<MedecinInfo>();

        public void OnGet()
        {
            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";
                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = "SELECT * FROM Medecins";
                using SqlCommand cmd = new SqlCommand(sql, con);
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    MedecinInfo med = new MedecinInfo();
                    med.MedecinID = rd.GetInt32(0);
                    med.Nom = rd.GetString(1);
                    med.Prenom = rd.GetString(2);
                    med.Specialite = rd.GetString(3);
                    med.Email = rd.IsDBNull(4) ? "" : rd.GetString(4);
                    med.Telephone = rd.IsDBNull(5) ? "" : rd.GetString(5);
                    med.Adresse = rd.IsDBNull(6) ? "" : rd.GetString(6);
                    med.DateEmbauche = rd.GetDateTime(7).ToString("yyyy-MM-dd");
                    med.Salaire = rd.IsDBNull(8) ? 0 : rd.GetDecimal(8);
                    med.Sexe = rd.IsDBNull(9) ? "" : rd.GetString(9);
                    med.Statut = rd.IsDBNull(10) ? "" : rd.GetString(10);

                    listMedecins.Add(med);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }
    }

    public class MedecinInfo
    {
        public int MedecinID;
        public string Nom;
        public string Prenom;
        public string Specialite;
        public string Email;
        public string Telephone;
        public string Adresse;
        public string DateEmbauche;
        public decimal Salaire;
        public string Sexe;
        public string Statut;
    }
}
