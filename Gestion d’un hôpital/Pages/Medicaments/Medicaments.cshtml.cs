using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Gesthopital.Pages.Medicaments
{
    public class MedicamentsModel : PageModel
    {
        public List<MedicamentInfo> ListeMedicaments { get; set; } = new();

        public void OnGet()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Medicaments";

            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                MedicamentInfo m = new MedicamentInfo
                {
                    MedicamentID = rd.GetInt32(0),
                    NomMedicament = rd.GetString(1),
                    Prix = rd.GetDecimal(2),
                    Stock = rd.GetInt32(3),
                    DateExpiration = rd.IsDBNull(4) ? null : rd.GetDateTime(4),
                    Statut = rd.GetString(5)
                };
                ListeMedicaments.Add(m);
            }
        }

        public class MedicamentInfo
        {
            public int MedicamentID { get; set; }
            public string NomMedicament { get; set; }
            public decimal Prix { get; set; }
            public int Stock { get; set; }
            public DateTime? DateExpiration { get; set; }
            public string Statut { get; set; }
        }
    }
}
