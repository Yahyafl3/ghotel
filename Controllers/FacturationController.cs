using Ghotel.Data;
using Ghotel.Models;
using Ghotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Admin,Receptionniste")]
    public class FacturationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FacturationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var factures = await _context.Factures
                .Include(f => f.Reservation)
                    .ThenInclude(r => r.Client)
                .Include(f => f.Reservation)
                    .ThenInclude(r => r.Chambre)
                .OrderByDescending(f => f.DateFacture)
                .ToListAsync();
            return View(factures);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var facture = await _context.Factures
                .Include(f => f.Reservation)
                .ThenInclude(r => r.Client)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (facture == null)
                return NotFound();

            // Charger les paiements associés à cette réservation
            var paiements = await _context.Paiements
                .Where(p => p.ReservationId == facture.ReservationId)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
            
            ViewBag.Paiements = paiements;

            return View(facture);
        }

        public async Task<IActionResult> Create()
        {
            var reservations = await _context.Reservations.Include(r => r.Client).ToListAsync();
            ViewData["ReservationId"] = new SelectList(reservations ?? new List<Reservation>(), "Id", "Id");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Facture facture)
        {
            if (ModelState.IsValid)
            {
                facture.Numero = "FAC-" + DateTime.Now.Ticks;
                _context.Add(facture);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(
                await _context.Reservations.Include(r => r.Client).ToListAsync(),
                "Id", "Id", facture.ReservationId);
            return View(facture);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var facture = await _context.Factures.FindAsync(id);
            if (facture == null)
                return NotFound();

            var reservations = await _context.Reservations.Include(r => r.Client).ToListAsync();
            ViewData["ReservationId"] = new SelectList(reservations ?? new List<Reservation>(), "Id", "Id", facture.ReservationId);
            return View(facture);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Facture facture)
        {
            if (id != facture.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(facture);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FactureExists(facture.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReservationId"] = new SelectList(
                await _context.Reservations.Include(r => r.Client).ToListAsync(),
                "Id", "Id", facture.ReservationId);
            return View(facture);
        }

        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var facture = await _context.Factures
                .Include(f => f.Reservation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (facture == null)
                return NotFound();

            return View(facture);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var facture = await _context.Factures.FindAsync(id);
            if (facture != null)
            {
                _context.Factures.Remove(facture);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportPdf()
        {
            var factures = await _context.Factures
                .Include(f => f.Reservation)
                .ThenInclude(r => r.Client)
                .ToListAsync();
            var headers = new List<string> { "Numéro", "Client", "Montant Total", "Montant Payé", "Montant Restant", "Date" };
            var rows = factures.Select(f => new List<string>
            {
                f.Numero ?? "",
                f.Reservation?.Client?.Nom ?? "",
                f.MontantTotal.ToString("C"),
                f.MontantPaye.ToString("C"),
                f.MontantRestant.ToString("C"),
                f.DateFacture.ToString("dd/MM/yyyy")
            }).ToList();

            var pdf = ExportService.ExportToPdf("Liste des Factures", headers, rows);
            return File(pdf, "application/pdf", $"factures_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        public async Task<IActionResult> ExportExcel()
        {
            var factures = await _context.Factures
                .Include(f => f.Reservation)
                .ThenInclude(r => r.Client)
                .ToListAsync();
            var headers = new List<string> { "Numéro", "Client", "Montant Total", "Montant Payé", "Montant Restant", "Date" };
            var rows = factures.Select(f => new List<string>
            {
                f.Numero ?? "",
                f.Reservation?.Client?.Nom ?? "",
                f.MontantTotal.ToString("C"),
                f.MontantPaye.ToString("C"),
                f.MontantRestant.ToString("C"),
                f.DateFacture.ToString("dd/MM/yyyy")
            }).ToList();

            var excel = ExportService.ExportToExcel("Liste des Factures", headers, rows);
            return File(excel, "text/csv", $"factures_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        private bool FactureExists(int id)
        {
            return _context.Factures.Any(e => e.Id == id);
        }
    }
}
