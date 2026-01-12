using Ghotel.Data;
using Ghotel.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Receptionniste")]
    public class ReceptionistDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReceptionistDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Calculer les réservations par mois des 6 derniers mois
            var reservationsParMois = new Dictionary<string, int>();
            
            for (int i = 5; i >= 0; i--)
            {
                var mois = DateTime.Now.AddMonths(-i);
                var moisNom = mois.ToString("MMM yyyy");
                
                var nbReservations = await _context.Reservations
                    .CountAsync(r => r.DateCreation.Month == mois.Month && r.DateCreation.Year == mois.Year);
                
                reservationsParMois[moisNom] = nbReservations;
            }

            // Calculer les statistiques de facturation
            var factures = await _context.Factures.ToListAsync();
            var facturesPayees = factures.Count(f => f.MontantRestant == 0);
            var facturesImpayees = factures.Count(f => f.MontantRestant > 0);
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
                RevenuMois = await _context.Reservations
                    .Where(r => r.DateCreation.Month == DateTime.Now.Month && r.DateCreation.Year == DateTime.Now.Year)
                    .SumAsync(r => r.MontantTotal),
                ReservationsRecentes = await _context.Reservations
                    .Include(r => r.Client)
                    .Include(r => r.Chambre)
                    .OrderByDescending(r => r.DateCreation)
                    .Take(5)
                    .ToListAsync(),
                PaiementsRecents = await _context.Paiements
                    .OrderByDescending(p => p.DatePaiement)
                    .Take(5)
                    .ToListAsync(),
                ReservationsParMois = reservationsParMois,
                // Statistiques de facturation
                FacturesPayees = facturesPayees,
                FacturesImpayees = facturesImpayees,
                MontantPaye = montantPaye,
                MontantRestant = montantRestant
            };

            return View(model);
        }
    }
}
