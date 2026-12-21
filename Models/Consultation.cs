using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetCareAG.Models
{
    public class Consultation : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        // Date et heure de consultation
        [Required(ErrorMessage = "La date de consultation est obligatoire.")]
        [Display(Name = "Date et heure de consultation")]
        public DateTime DateConsultation { get; set; }

        // Motif de consultation
        [Required(ErrorMessage = "Le motif est obligatoire.")]
        [StringLength(250, ErrorMessage = "Le motif ne doit pas dépasser 250 caractères.")]
        public string Motif { get; set; } = string.Empty;

        // Diagnostic
        [StringLength(500, ErrorMessage = "Le diagnostic ne doit pas dépasser 500 caractères.")]
        public string? Diagnostic { get; set; }

        // Traitement
        [StringLength(500, ErrorMessage = "Le traitement ne doit pas dépasser 500 caractères.")]
        public string? Traitement { get; set; }

        // Statut de consultation
        [EnumDataType(typeof(StatutConsultation),
            ErrorMessage = "Le statut sélectionné est invalide.")]
        public StatutConsultation Statut { get; set; }
            = StatutConsultation.Planifiee;

        // Relation avec Animal
        [Required(ErrorMessage = "Veuillez sélectionner un animal.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Veuillez sélectionner un animal.")]
        [Display(Name = "Animal")]
        [ForeignKey("Animal")]
        public int AnimalId { get; set; }

        [ValidateNever]
        public Animal Animal { get; set; } = null!;

        // Relation avec Veterinaire
        [Required(ErrorMessage = "Veuillez sélectionner un vétérinaire.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Veuillez sélectionner un vétérinaire.")]
        [Display(Name = "Vétérinaire")]
        [ForeignKey("Veterinaire")]
        public int VeterinaireId { get; set; }

        [ValidateNever]
        public Veterinaire Veterinaire { get; set; } = null!;

        // Validation personnalisée
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            // Vérifier la date
            if (DateConsultation == default)
            {
                yield return new ValidationResult(
                    "La date de consultation est obligatoire.",
                    new[] { nameof(DateConsultation) });
            }

            // Vérifier les consultations terminées
            if (Statut == StatutConsultation.Terminee)
            {
                // Vérifier le diagnostic
                if (string.IsNullOrWhiteSpace(Diagnostic))
                {
                    yield return new ValidationResult(
                        "Le diagnostic est obligatoire pour une consultation terminée.",
                        new[] { nameof(Diagnostic) });
                }

                // Vérifier le traitement
                if (string.IsNullOrWhiteSpace(Traitement))
                {
                    yield return new ValidationResult(
                        "Veuillez renseigner le traitement ou indiquer qu'aucun traitement n'est nécessaire.",
                        new[] { nameof(Traitement) });
                }

                // Interdire une date future
                if (DateConsultation > DateTime.Now)
                {
                    yield return new ValidationResult(
                        "Une consultation terminée ne peut pas avoir une date future.",
                        new[] { nameof(DateConsultation) });
                }
            }
        }
    }
}