using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareAG.Data;
using VetCareAG.Models;

namespace VetCareAG.Controllers
{
    public class VeterinairesController : Controller
    {
        private readonly VetCareDbContext _context;

        public VeterinairesController(VetCareDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var veterinaires = await _context.Veterinaires.ToListAsync();

            return View(veterinaires);
        }
                
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
              
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Veterinaire veterinaire)
        {
            if (ModelState.IsValid)
            {
                _context.Veterinaires.Add(veterinaire);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(veterinaire);
        }
               
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var veterinaire = await _context.Veterinaires.FindAsync(id);

            if (veterinaire == null)
            {
                return NotFound();
            }

            return View(veterinaire);
        }

        // Enregistrer les modifications
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Veterinaire veterinaire)
        {
            if (id != veterinaire.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var ancien = await _context.Veterinaires.FindAsync(id);

                if (ancien == null)
                {
                    return NotFound();
                }

                ancien.Nom = veterinaire.Nom;
                ancien.Prenom = veterinaire.Prenom;
                ancien.Telephone = veterinaire.Telephone;
                ancien.Email = veterinaire.Email;
                ancien.Specialite = veterinaire.Specialite;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(veterinaire);
        }

        // Afficher la page de confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var veterinaire = await _context.Veterinaires.FindAsync(id);

            if (veterinaire == null)
            {
                return NotFound();
            }

            return View(veterinaire);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var veterinaire = await _context.Veterinaires.FindAsync(id);

            if (veterinaire == null)
            {
                return NotFound();
            }

            bool possedeConsultations = await _context.Consultations
                .AnyAsync(c => c.VeterinaireId == id);

            if (possedeConsultations)
            {
                ModelState.AddModelError("",
                    "Ce vétérinaire possède des consultations enregistrées.");

                return View("Delete", veterinaire);
            }

            _context.Veterinaires.Remove(veterinaire);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}