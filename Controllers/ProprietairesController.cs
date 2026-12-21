using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareAG.Data;
using VetCareAG.Models;

namespace VetCareAG.Controllers
{
    public class ProprietairesController : Controller
    {
        private readonly VetCareDbContext _context;
        public ProprietairesController(VetCareDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var proprietaires = await _context.Proprietaires.ToListAsync();
            return View(proprietaires);
        }

        // Afficher le formulaire d'ajout
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Enregistrer le propriétaire
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proprietaire proprietaire)
        {
            if (ModelState.IsValid)
            {
                _context.Proprietaires.Add(proprietaire);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(proprietaire);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var proprietaire = await _context.Proprietaires.FindAsync(id);
            if (proprietaire == null)
            {
                return NotFound();
            }
            return View(proprietaire);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proprietaire proprietaire)
        {
            if (id != proprietaire.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var ancien = await _context.Proprietaires.FindAsync(id);

                if (ancien == null)
                {
                    return NotFound();
                }

                ancien.Nom = proprietaire.Nom;
                ancien.Prenom = proprietaire.Prenom;
                ancien.Telephone = proprietaire.Telephone;
                ancien.Email = proprietaire.Email;
                ancien.Adresse = proprietaire.Adresse;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(proprietaire);
        }
        
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var proprietaire = await _context.Proprietaires.FindAsync(id);

            if (proprietaire == null)
            {
                return NotFound();
            }

            return View(proprietaire);
        }

        // Supprimer le propriétaire
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proprietaire = await _context.Proprietaires.FindAsync(id);

            if (proprietaire == null)
            {
                return NotFound();
            }
            
            bool possedeAnimaux = await _context.Animaux
                .AnyAsync(a => a.ProprietaireId == id);

            if (possedeAnimaux)
            {
                ModelState.AddModelError("",
                    "Ce propriétaire possède des animaux enregistrés.");

                return View("Delete", proprietaire);
            }

            _context.Proprietaires.Remove(proprietaire);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }

}
