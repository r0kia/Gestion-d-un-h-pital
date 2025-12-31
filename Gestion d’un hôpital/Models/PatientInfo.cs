namespace Gestion_d_un_hôpital.Models
{
    public class PatientInfo
    {
        public int PatientsID { get; set; }  // 🔥 IMPORTANT

        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string DateNaissance { get; set; }
        public string Sexe { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
        public string DateInscription { get; set; }
    }
}
