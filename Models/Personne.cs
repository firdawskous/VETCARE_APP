using System.ComponentModel.DataAnnotations;

namespace VetCareAG.Models
{
    public abstract class Personne
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères.")]
        [RegularExpression(@"^[\p{L}]+([ '\-’][\p{L}]+)*$",
            ErrorMessage = "Le nom ne doit pas contenir de chiffres.")]
        public string Nom { get; set; } = string.Empty;


        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Le prénom doit contenir entre 2 et 50 caractères.")]
        [RegularExpression(@"^[\p{L}]+([ '\-’][\p{L}]+)*$",
            ErrorMessage = "Le prénom ne doit pas contenir de chiffres.")]
        public string Prenom { get; set; } = string.Empty;


        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [RegularExpression(@"^(0[5-7][0-9]{8}|\+212[5-7][0-9]{8})$",
            ErrorMessage = "Veuillez saisir un numéro de téléphone marocain valide.")]
        public string Telephone { get; set; } = string.Empty;


        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Veuillez saisir une adresse email valide.")]
        public string Email { get; set; } = string.Empty;
    }
}