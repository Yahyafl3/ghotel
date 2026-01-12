using Ghotel.Data;
using Ghotel.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Calculer les revenus mensuels des 6 derniers mois
            var revenusMensuels = new Dictionary<string, decimal>();
            var reservationsParMois = new Dictionary<string, int>();
            
            for (int i = 5; i >= 0; i--)
            {
                var mois = DateTime.Now.AddMonths(-i);
                var moisNom = mois.ToString("MMM yyyy");
                
                var revenu = await _context.Reservations
                    .Where(r => r.DateCreation.Month == mois.Month && r.DateCreation.Year == mois.Year)
                    .SumAsync(r => r.MontantTotal);
                    
                var nbReservations = await _context.Reservations
                    .CountAsync(r => r.DateCreation.Month == mois.Month && r.DateCreation.Year == mois.Year);
                
                revenusMensuels[moisNom] = revenu;
                reservationsParMois[moisNom] = nbReservations;
            }

            // Calculer les statistiques de facturation
            var factures = await _context.Factures.ToListAsync();
            var totalFactures = factures.Count;
            var facturesPayees = factures.Count(f => f.MontantRestant == 0);
            var facturesImpayees = factures.Count(f => f.MontantRestant > 0);
            var montantTotalFactures = factures.Sum(f => f.MontantTotal);
            var montantPaye = factures.Sum(f => f.MontantPaye);
            var montantRestant = factures.Sum(f => f.MontantRestant);

            var model = new DashboardViewModel
            {
                TotalChambres = await _context.Chambres.CountAsync(),
                ChambresDisponibles = await _context.Chambres.CountAsync(c => c.Etat == Models.EtatChambre.Disponible),
                ChambresOccupees = await _context.Chambres.CountAsync(c => c.Etat == Models.EtatChambre.Occupee),
                TotalClients = await _context.Clients.CountAsync(),
                TotalReservations = await _context.Reservations.CountAsync(),
                ReservationsConfirmees = await _context.Reservations.CountAsync(r => r.Etat == Models.EtatReservation.Confirmee),
                RevenuTotal = await _context.Reservations.SumAsync(r => r.MontantTotal),
                RevenuMois = await _context.Reservations
                    .Where(r => r.DateCreation.Month == DateTime.Now.Month && r.DateCreation.Year == DateTime.Now.Year)
                    .SumAsync(r => r.MontantTotal),
                ReservationsRecentes = await _context.Reservations
                    .Include(r => r.Client)
                    .Include(r => r.Chambre)
                    .OrderByDescending(r => r.DateCreation)
                    .Take(5)
                    .ToListAsync(),
                ChambresEnMaintenance = await _context.Chambres
                    .Where(c => c.Etat == Models.EtatChambre.Maintenance)
                    .ToListAsync(),
                PaiementsRecents = await _context.Paiements
                    .OrderByDescending(p => p.DatePaiement)
                    .Take(5)
                    .ToListAsync(),
                RevenusMensuels = revenusMensuels,
                ReservationsParMois = reservationsParMois,
                // Statistiques de facturation
                TotalFactures = totalFactures,
                FacturesPayees = facturesPayees,
                FacturesImpayees = facturesImpayees,
                MontantTotalFactures = montantTotalFactures,
                MontantPaye = montantPaye,
                MontantRestant = montantRestant
            };

            return View(model);
        }
    }
}
