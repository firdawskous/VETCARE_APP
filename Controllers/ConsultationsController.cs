using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareAG.Data;
using VetCareAG.Models;

namespace VetCareAG.Controllers
{
    public class ConsultationsController : Controller
    {
        private readonly VetCareDbContext _context;

        public ConsultationsController(VetCareDbContext context)
        {
            _context = context;
        }

        // READ : Afficher les consultations
        public async Task<IActionResult> Index()
        {
            var consultations = await _context.Consultations
                .Include(c => c.Animal)
                .Include(c => c.Veterinaire)
                .OrderByDescending(c => c.DateConsultation)
                .ToListAsync();

            return View(consultations);
        }

        // Charger les listes des animaux et vétérinaires
        private async Task ChargerListes(
            int? animalId = null,
            int? veterinaireId = null)
        {
            var animaux = await _context.Animaux
                .Include(a => a.Proprietaire)
                .Select(a => new
                {
                    a.Id,
                    NomComplet = a.Nom + " - " +
                        a.Proprietaire.Nom + " " +
                        a.Proprietaire.Prenom
                })
                .ToListAsync();

            var veterinaires = await _context.Veterinaires
                .Select(v => new
                {
                    v.Id,
                    NomComplet = v.Nom + " " + v.Prenom
                })
                .ToListAsync();

            ViewBag.AnimalId = new SelectList(
                animaux, "Id", "NomComplet", animalId);

            ViewBag.VeterinaireId = new SelectList(
                veterinaires, "Id", "NomComplet",
                veterinaireId);
        }

        // Vérifier les relations
        private async Task VerifierRelations(
            Consultation consultation)
        {
            bool animalExiste = await _context.Animaux
                .AnyAsync(a => a.Id == consultation.AnimalId);

            bool veterinaireExiste = await _context.Veterinaires
                .AnyAsync(v => v.Id == consultation.VeterinaireId);

            if (!animalExiste)
            {
                ModelState.AddModelError("AnimalId",
                    "Veuillez sélectionner un animal valide.");
            }

            if (!veterinaireExiste)
            {
                ModelState.AddModelError("VeterinaireId",
                    "Veuillez sélectionner un vétérinaire valide.");
            }

            if (!Enum.IsDefined(consultation.Statut))
            {
                ModelState.AddModelError("Statut",
                    "Veuillez sélectionner un statut valide.");
            }
        }

        // CREATE : Afficher le formulaire
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await ChargerListes();

            var consultation = new Consultation
            {
                DateConsultation = DateTime.Now,
                Statut = StatutConsultation.Planifiee
            };

            return View(consultation);
        }

        // CREATE : Enregistrer une consultation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("DateConsultation,Motif,Diagnostic,Traitement,Statut,AnimalId,VeterinaireId")]
            Consultation consultation)
        {
            ModelState.Remove("Animal");
            ModelState.Remove("Veterinaire");

            await VerifierRelations(consultation);

            if (ModelState.IsValid)
            {
                _context.Consultations.Add(consultation);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await ChargerListes(
                consultation.AnimalId,
                consultation.VeterinaireId);

            return View(consultation);
        }

        // UPDATE : Afficher le formulaire de modification
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var consultation = await _context.Consultations
                .FindAsync(id);

            if (consultation == null)
            {
                return NotFound();
            }

            await ChargerListes(
                consultation.AnimalId,
                consultation.VeterinaireId);

            return View(consultation);
        }

        // UPDATE : Enregistrer les modifications
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,DateConsultation,Motif,Diagnostic,Traitement,Statut,AnimalId,VeterinaireId")]
            Consultation consultation)
        {
            if (id != consultation.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Animal");
            ModelState.Remove("Veterinaire");

            await VerifierRelations(consultation);

            if (ModelState.IsValid)
            {
                var ancienne = await _context.Consultations
                    .FindAsync(id);

                if (ancienne == null)
                {
                    return NotFound();
                }

                ancienne.DateConsultation =
                    consultation.DateConsultation;

                ancienne.Motif = consultation.Motif;
                ancienne.Diagnostic = consultation.Diagnostic;
                ancienne.Traitement = consultation.Traitement;
                ancienne.Statut = consultation.Statut;
                ancienne.AnimalId = consultation.AnimalId;
                ancienne.VeterinaireId =
                    consultation.VeterinaireId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await ChargerListes(
                consultation.AnimalId,
                consultation.VeterinaireId);

            return View(consultation);
        }

        // DELETE : Afficher la confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var consultation = await _context.Consultations
                .Include(c => c.Animal)
                .Include(c => c.Veterinaire)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (consultation == null)
            {
                return NotFound();
            }

            return View(consultation);
        }

        // DELETE : Confirmer la suppression
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consultation = await _context.Consultations
                .FindAsync(id);

            if (consultation == null)
            {
                return NotFound();
            }

            _context.Consultations.Remove(consultation);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}