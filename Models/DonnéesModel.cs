using System.ComponentModel.DataAnnotations;

namespace TPLOCAL1.Models
{
    public class DonnéesModel
    {

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        public string Nom { get; set; }
        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        public string Prenom { get; set; }
        [Required(ErrorMessage = "Le genre est obligatoire.")]
        public string Genre { get; set; }
        [Required(ErrorMessage = "L'adresse est obligatoire.")]
        public string Adresse { get; set; }
        [Required(ErrorMessage = "La ville est obligatoire.")]
        public string Ville { get; set; }
        [Required(ErrorMessage = "Le code postal est obligatoire.")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "Le code postal doit contenir 5 chiffres.")]
        public string CodePostal { get; set; }
        [Required(ErrorMessage = "L'email est obligatoire.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Entrer un email valide.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "La date de début de formation est obligatoire.")]
        public string DateDebutFormation { get; set; }
        [Required(ErrorMessage = "Le type de formation est obligatoire.")]
        public string TypeFormation { get; set; }
        [Required(ErrorMessage = "Ce champ est obligatoire.")]
        public string FormationCobol { get; set; }
        [Required(ErrorMessage = "Ce champ est obligatoire.")]
        public string FormationCSharp { get; set; }

    }
}
