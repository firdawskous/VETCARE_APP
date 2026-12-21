using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareAG.Data;
using VetCareAG.Models;
using System.Diagnostics;

namespace VetCareAG.Controllers
{
    public class HomeController : Controller
    {
        private readonly VetCareDbContext _context;

        public HomeController(VetCareDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardViewModel
            {
                NombreProprietaires =
                    await _context.Proprietaires.CountAsync(),

                NombreVeterinaires =
                    await _context.Veterinaires.CountAsync(),

                NombreAnimaux =
                    await _context.Animaux.CountAsync(),

                NombreConsultations =
                    await _context.Consultations.CountAsync(),

                ConsultationsPlanifiees =
                    await _context.Consultations.CountAsync(
                        c => c.Statut == StatutConsultation.Planifiee),

                ConsultationsTerminees =
                    await _context.Consultations.CountAsync(
                        c => c.Statut == StatutConsultation.Terminee)
            };

            return View(dashboard);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}