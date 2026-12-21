using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareAG.Data;
using VetCareAG.Models;

namespace VetCareAG.Controllers
{
    public class AnimauxController : Controller
    {
        private readonly VetCareDbContext _context;

        public AnimauxController(VetCareDbContext context)
        {
            _context = context;
        }

        // Afficher la liste des animaux
        public async Task<IActionResult> Index()
        {
            var animaux = await _context.Animaux
                .Include(a => a.Proprietaire)
                .ToListAsync();

            return View(animaux);
        }

        // Charger la liste des propriétaires
        private async Task ChargerProprietaires(int? id = null)
        {
            var proprietaires = await _context.Proprietaires
                .Select(p => new
                {
                    p.Id,
                    NomComplet = p.Nom + " " + p.Prenom
                })
                .ToListAsync();

            ViewBag.ProprietaireId = new SelectList(
                proprietaires, "Id", "NomComplet", id);
        }

        // Afficher le formulaire
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await ChargerProprietaires();

            return View();
        }

        // Enregistrer un animal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nom,Espece,Race,DateNaissance,ProprietaireId")]
            Animal animal)
        {
            ModelState.Remove(nameof(Animal.Proprietaire));

            bool existe = await _context.Proprietaires
                .AnyAsync(p => p.Id == animal.ProprietaireId);

            if (!existe)
            {
                ModelState.AddModelError("ProprietaireId",
                    "Veuillez sélectionner un propriétaire valide.");
            }

            if (ModelState.IsValid)
            {
                _context.Animaux.Add(animal);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await ChargerProprietaires(animal.ProprietaireId);

            return View(animal);
        }
        // Afficher le formulaire de modification
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var animal = await _context.Animaux.FindAsync(id);

            if (animal == null)
            {
                return NotFound();
            }

            await ChargerProprietaires(animal.ProprietaireId);

            return View(animal);
        }

        // Enregistrer les modifications
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Nom,Espece,Race,DateNaissance,ProprietaireId")]
    Animal animal)
        {
            if (id != animal.Id)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(Animal.Proprietaire));

            bool existe = await _context.Proprietaires
                .AnyAsync(p => p.Id == animal.ProprietaireId);

            if (!existe)
            {
                ModelState.AddModelError("ProprietaireId",
                    "Veuillez sélectionner un propriétaire valide.");
            }

            if (ModelState.IsValid)
            {
                var ancien = await _context.Animaux.FindAsync(id);

                if (ancien == null)
                {
                    return NotFound();
                }

                ancien.Nom = animal.Nom;
                ancien.Espece = animal.Espece;
                ancien.Race = animal.Race;
                ancien.DateNaissance = animal.DateNaissance;
                ancien.ProprietaireId = animal.ProprietaireId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await ChargerProprietaires(animal.ProprietaireId);

            return View(animal);
        }
        // Afficher la page de confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var animal = await _context.Animaux
                .Include(a => a.Proprietaire)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }

        // Confirmer la suppression
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animaux
                .Include(a => a.Proprietaire)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
            {
                return NotFound();
            }

            bool possedeConsultations = await _context.Consultations
                .AnyAsync(c => c.AnimalId == id);

            if (possedeConsultations)
            {
                ModelState.AddModelError("",
                    "Impossible de supprimer cet animal car il possède des consultations.");

                return View("Delete", animal);
            }

            _context.Animaux.Remove(animal);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}