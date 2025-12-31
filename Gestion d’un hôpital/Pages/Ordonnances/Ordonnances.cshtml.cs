using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hôpital.Pages.Ordonnances
{
    public class OrdonnancesModel : PageModel
    {
        public List<OrdonnanceInfo> ListeOrdonnances { get; set; } = new();

        public void OnGet()
        {
            try
            {
                string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

                using SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"
                SELECT 
                    o.OrdonnanceID,
                    p.Nom + ' ' + p.Prenom AS Patient,
                    m.NomMedicament AS Medicament,
                    o.Quantite,
                    o.Posologie,
                    o.DureeTraitement,
                    o.DateOrdonnance
                FROM Ordonnances o
                JOIN Consultations c ON o.ConsultationID = c.ConsultationID
                JOIN Patients p ON c.PatientID = p.PatientID
                JOIN Medicaments m ON o.MedicamentID = m.MedicamentID
                ORDER BY o.DateOrdonnance DESC";

                using SqlCommand cmd = new SqlCommand(sql, con);
                using SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    ListeOrdonnances.Add(new OrdonnanceInfo
                    {
                        OrdonnanceID = rd.GetInt32(0),
                        Patient = rd.GetString(1),
                        Medicament = rd.GetString(2),
                        Quantite = rd.GetInt32(3),
                        Posologie = rd.GetString(4),
                        DureeTraitement = rd.IsDBNull(5) ? "" : rd.GetString(5),
                        DateOrdonnance = rd.GetDateTime(6)
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur SQL Ordonnances : " + ex.Message);
            }
        }

        public class OrdonnanceInfo
        {
            public int OrdonnanceID { get; set; }
            public string Patient { get; set; }
            public string Medicament { get; set; }
            public int Quantite { get; set; }
            public string Posologie { get; set; }
            public string DureeTraitement { get; set; }
            public DateTime DateOrdonnance { get; set; }
        }
    }
}
