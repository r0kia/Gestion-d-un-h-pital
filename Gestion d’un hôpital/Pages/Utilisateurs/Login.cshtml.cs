using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Gestion_d_un_hopital.Pages.Utilisateurs
{
    public class LoginModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public LoginModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Champs liés au formulaire
        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string MotDePasse { get; set; }

        public string Erreur { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // ✅ Vérification simple
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(MotDePasse))
            {
                Erreur = "Veuillez remplir tous les champs";
                return Page();
            }

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string sql = @"
                SELECT Role
                FROM Utilisateurs
                WHERE Email = @email
                  AND MotDePasse = @mdp
                  AND Actif = 1";

            using SqlCommand cmd = new SqlCommand(sql, con);

            // ✅ PARAMÈTRES CORRECTS (plus d’erreur @mdp)
            cmd.Parameters.Add("@email", System.Data.SqlDbType.NVarChar).Value = Email;
            cmd.Parameters.Add("@mdp", System.Data.SqlDbType.NVarChar).Value = MotDePasse;

            object role = cmd.ExecuteScalar();

            if (role == null)
            {
                Erreur = "Email ou mot de passe incorrect";
                return Page();
            }

            // ✅ Sauvegarde du rôle en session
            HttpContext.Session.SetString("Role", role.ToString());

            // ✅ Redirection selon le rôle
            return role.ToString() switch
            {
                "Admin" => RedirectToPage("/Index"),
                "Medecin" => RedirectToPage("/Medecins/Dashboard"),
                "Secretaire" => RedirectToPage("/Secretaire/Dashboard"),
                _ => RedirectToPage("/Utilisateurs/Login")
            };
        }
    }
}
