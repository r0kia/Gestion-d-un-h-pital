using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Services
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int ServiceID { get; set; }

        public string NomService { get; set; }

        public void OnGet(int id)
        {
            ServiceID = id;

            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "SELECT NomService FROM Services WHERE ServiceID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                NomService = rd.GetString(0);
            }
        }

        public IActionResult OnPost()
        {
            string cs = "Data Source=DESKTOP-CT3P7EA\\SQLEXPRESS;Initial Catalog=GesthopitalBD;Integrated Security=True;TrustServerCertificate=True";

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = "DELETE FROM Services WHERE ServiceID=@id";
            using SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", ServiceID);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Services/Services");
        }
    }
}

