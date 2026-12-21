using System.ComponentModel.DataAnnotations;

namespace VetCareAG.Models
{
    public class Proprietaire : Personne
    {
        [Required(ErrorMessage = "L'adresse est obligatoire.")]
        public string Adresse { get; set; } = string.Empty;

        public ICollection<Animal> Animaux { get; set; }
            = new List<Animal>();
    }
}