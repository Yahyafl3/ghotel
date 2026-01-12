using Ghotel.Data;
using Ghotel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Admin,Receptionniste")]
    public class PaiementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaiementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int factureId, decimal montant, MethodePaiement methode, string? reference)
        {
            var facture = await _context.Factures
                .Include(f => f.Reservation)
                .FirstOrDefaultAsync(f => f.Id == factureId);

            if (facture == null)
            {
                TempData["Error"] = "Facture introuvable.";
                return RedirectToAction("Index", "Facturation");
            }

            if (montant <= 0 || montant > facture.MontantRestant)
            {
                TempData["Error"] = "Montant invalide.";
                return RedirectToAction("Details", "Facturation", new { id = factureId });
            }

            // Créer le paiement
            var paiement = new Paiement
            {
                ReservationId = facture.ReservationId,
                Montant = montant,
                Methode = methode,
                Reference = reference,
                DatePaiement = DateTime.Now
            };
            _context.Paiements.Add(paiement);

            // Mettre à jour la facture
            facture.MontantPaye += montant;
            facture.MontantRestant -= montant;
            _context.Update(facture);

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Paiement de {montant:C} enregistré avec succès !";
            return RedirectToAction("Details", "Facturation", new { id = factureId });
        }

        public async Task<IActionResult> Index(int? reservationId)
        {
            var query = _context.Paiements
                .Include(p => p.Reservation)
                .ThenInclude(r => r.Client)
                .AsQueryable();

            if (reservationId.HasValue)
            {
                query = query.Where(p => p.ReservationId == reservationId.Value);
            }

            var paiements = await query.OrderByDescending(p => p.DatePaiement).ToListAsync();
            return View(paiements);
        }
    }
}
