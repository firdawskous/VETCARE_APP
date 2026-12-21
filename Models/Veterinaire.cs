using System.ComponentModel.DataAnnotations;

namespace VetCareAG.Models
{
    public class Veterinaire : Personne
    {
        [Required(ErrorMessage = "La spécialité est obligatoire.")]

        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "La spécialité doit contenir entre 3 et 100 caractères.")]

        [RegularExpression(@"^[\p{L}\s'-]+$",
            ErrorMessage = "La spécialité doit contenir uniquement des lettres, des espaces, des apostrophes ou des tirets.")]

        public string Specialite { get; set; } = string.Empty;

        public ICollection<Consultation> Consultations { get; set; }
            = new List<Consultation>();
    }
}