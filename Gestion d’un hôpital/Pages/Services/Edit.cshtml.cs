using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Services
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public ServiceInfo Service { get; set; } = new ServiceInfo();

        public void OnGet(int id)
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT * FROM Services WHERE ServiceID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                Service.ServiceID = rd.GetInt32(0);
                Service.NomService = rd.GetString(1);
                Service.Description = rd.IsDBNull(2) ? "" : rd.GetString(2);
            }
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";
            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"UPDATE Services 
                           SET NomService=@n, Description=@d
                           WHERE ServiceID=@id";

            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@n", Service.NomService);
            cmd.Parameters.AddWithValue("@d", (object?)Service.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", Service.ServiceID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Services/Services");
        }

        public class ServiceInfo
        {
            public int ServiceID { get; set; }
            public string NomService { get; set; }
            public string Description { get; set; }
        }
    }
}

