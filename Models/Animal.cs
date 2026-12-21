using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetCareAG.Models
{
    public class Animal : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'espèce est obligatoire.")]
        [StringLength(50, ErrorMessage = "L'espèce ne doit pas dépasser 50 caractères.")]
        [RegularExpression(@"^[a-zA-ZÀ-ÖØ-öø-ÿ\s-]+$",
    ErrorMessage = "L'espèce doit contenir uniquement des lettres.")]
        public string Espece { get; set; } = string.Empty;

        [Required(ErrorMessage = "La race est obligatoire.")]
        [StringLength(100, ErrorMessage = "La race ne doit pas dépasser 100 caractères.")]
        public string Race { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de naissance est obligatoire.")]
        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Veuillez sélectionner un propriétaire.")]
        [ForeignKey("Proprietaire")]
        public int ProprietaireId { get; set; }

        [ValidateNever]
        public Proprietaire Proprietaire { get; set; } = null!;

        public ICollection<Consultation> Consultations { get; set; }
            = new List<Consultation>();

        // Validation de la date de naissance
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (DateNaissance == default)
            {
                yield return new ValidationResult(
                    "La date de naissance est obligatoire.",
                    new[] { nameof(DateNaissance) });
            }
            else if (DateNaissance.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "La date de naissance ne peut pas être dans le futur.",
                    new[] { nameof(DateNaissance) });
            }
        }
    }
}