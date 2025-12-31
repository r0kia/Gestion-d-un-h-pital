using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Services
{
    public class ServicesModel : PageModel
    {
        public List<ServiceInfo> ListeServices { get; set; } = new();

        public void OnGet()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT ServiceID, NomService, Description FROM Services";
            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                ListeServices.Add(new ServiceInfo
                {
                    ServiceID = rd.GetInt32(0),
                    NomService = rd.GetString(1),
                    Description = rd.IsDBNull(2) ? "" : rd.GetString(2)
                });
            }
        }

        public class ServiceInfo
        {
            public int ServiceID { get; set; }
            public string NomService { get; set; }
            public string Description { get; set; }
        }
    }
}
