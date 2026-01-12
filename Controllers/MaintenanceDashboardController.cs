using Ghotel.Data;
using Ghotel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "PersonnelEntretien")]
    public class MaintenanceDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var chambres = await _context.Chambres.ToListAsync();
            
            ViewBag.TotalChambres = chambres.Count;
            ViewBag.ChambresDisponibles = chambres.Count(c => c.Etat == EtatChambre.Disponible);
            ViewBag.ChambresOccupees = chambres.Count(c => c.Etat == EtatChambre.Occupee);
            ViewBag.ChambresEnEntretien = chambres.Count(c => c.Etat == EtatChambre.Maintenance);
            ViewBag.ChambresEnNettoyage = chambres.Count(c => c.Etat == EtatChambre.Nettoyage);

            return View(chambres);
        }
    }
}
