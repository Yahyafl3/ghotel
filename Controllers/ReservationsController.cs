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
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .ToListAsync();
            return View(reservations);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["ClientId"] = new SelectList(await _context.Clients.ToListAsync(), "Id", "Nom");
            ViewData["ChambreId"] = new SelectList(await _context.Chambres.ToListAsync(), "Id", "Numero");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                // Vérifier les chevauchements
                var chevauchement = await _context.Reservations
                    .Where(r => r.ChambreId == reservation.ChambreId
                        && r.Etat != Models.EtatReservation.Annulee
                        && ((r.DateArrivee <= reservation.DateArrivee && reservation.DateArrivee < r.DateDepart)
                            || (r.DateArrivee < reservation.DateDepart && reservation.DateDepart <= r.DateDepart)
                            || (reservation.DateArrivee <= r.DateArrivee && r.DateDepart <= reservation.DateDepart)))
                    .FirstOrDefaultAsync();

                if (chevauchement != null)
                {
                    ModelState.AddModelError(string.Empty, "Cette chambre est déjà réservée pour ces dates");
                    ViewData["ClientId"] = new SelectList(await _context.Clients.ToListAsync(), "Id", "Nom", reservation.ClientId);
                    ViewData["ChambreId"] = new SelectList(await _context.Chambres.ToListAsync(), "Id", "Numero", reservation.ChambreId);
                    return View(reservation);
                }

                // Calculer le montant automatiquement
                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                {
                    var duree = reservation.DateDepart - reservation.DateArrivee;
                    
                    // MODE TEST RAPIDE : 1 minute = 1 jour (pour tests accélérés)
                    // Si la durée est moins de 24 heures, on compte 1 minute = 1 nuit
                    if (duree.TotalHours < 24)
                    {
                        var minutes = (int)duree.TotalMinutes;
                        if (minutes == 0) minutes = 1; // Minimum 1 minute = 1 nuit
                        
                        // 1 minute = 1 nuit complète
                        reservation.MontantTotal = minutes * chambre.PrixParNuit;
                    }
                    else
                    {
                        // MODE NORMAL : Calculer par jours (pour vraies réservations)
                        var nuits = duree.Days;
                        if (nuits == 0) nuits = 1;
                        reservation.MontantTotal = nuits * chambre.PrixParNuit;
                    }
                }

                // Ajouter la réservation
                _context.Add(reservation);
                await _context.SaveChangesAsync();

                // Mettre à jour l'état de la chambre à RÉSERVÉE
                if (chambre != null)
                {
                    chambre.Etat = Models.EtatChambre.Reservee;
                    _context.Update(chambre);
                    await _context.SaveChangesAsync();
                }

                // Créer automatiquement une facture pour cette réservation
                var facture = new Facture
                {
                    ReservationId = reservation.Id,
                    Numero = "FAC-" + DateTime.Now.Ticks,
                    MontantTotal = reservation.MontantTotal,
                    MontantPaye = 0,
                    MontantRestant = reservation.MontantTotal,
                    DateFacture = DateTime.Now,
                    DateEcheance = reservation.DateDepart.AddDays(7) // 7 jours après le départ
                };
                _context.Factures.Add(facture);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Réservation et facture créées avec succès !";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientId"] = new SelectList(await _context.Clients.ToListAsync(), "Id", "Nom", reservation.ClientId);
            ViewData["ChambreId"] = new SelectList(await _context.Chambres.ToListAsync(), "Id", "Numero", reservation.ChambreId);
            return View(reservation);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
                return NotFound();

            ViewData["ClientId"] = new SelectList(await _context.Clients.ToListAsync(), "Id", "Nom", reservation.ClientId);
            ViewData["ChambreId"] = new SelectList(await _context.Chambres.ToListAsync(), "Id", "Numero", reservation.ChambreId);
            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Reservation reservation)
        {
            if (id != reservation.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientId"] = new SelectList(await _context.Clients.ToListAsync(), "Id", "Nom", reservation.ClientId);
            ViewData["ChambreId"] = new SelectList(await _context.Chambres.ToListAsync(), "Id", "Numero", reservation.ChambreId);
            return View(reservation);
        }

        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
                return NotFound();

            return View(reservation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                // Marquer comme annulée au lieu de supprimer
                reservation.Etat = Models.EtatReservation.Annulee;
                _context.Update(reservation);

                // Libérer la chambre
                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                {
                    chambre.Etat = Models.EtatChambre.Disponible;
                    _context.Update(chambre);
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                // Marquer la réservation comme EN_COURS
                reservation.Etat = Models.EtatReservation.EnCours;
                _context.Update(reservation);

                // Mettre la chambre en OCCUPÉE
                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                {
                    chambre.Etat = Models.EtatChambre.Occupee;
                    _context.Update(chambre);
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                // Marquer la réservation comme COMPLÉTÉE
                reservation.Etat = Models.EtatReservation.Completee;
                _context.Update(reservation);

                // Mettre la chambre en NETTOYAGE
                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                {
                    chambre.Etat = Models.EtatChambre.Nettoyage;
                    _context.Update(chambre);
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsCompleted(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                // Marquer la réservation comme terminée
                reservation.Etat = Models.EtatReservation.Completee;
                _context.Update(reservation);

                // Mettre la chambre en NETTOYAGE
                var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
                if (chambre != null)
                {
                    chambre.Etat = Models.EtatChambre.Nettoyage;
                    _context.Update(chambre);
                }

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportPdf()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .ToListAsync();
            var headers = new List<string> { "Client", "Chambre", "Arrivée", "Départ", "État", "Montant" };
            var rows = reservations.Select(r => new List<string>
            {
                r.Client?.Nom ?? "",
                r.Chambre?.Numero ?? "",
                r.DateArrivee.ToString("dd/MM/yyyy"),
                r.DateDepart.ToString("dd/MM/yyyy"),
                r.Etat.ToString(),
                r.MontantTotal.ToString("C")
            }).ToList();

            var pdf = ExportService.ExportToPdf("Liste des Réservations", headers, rows);
            return File(pdf, "application/pdf", $"reservations_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        public async Task<IActionResult> ExportExcel()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .ToListAsync();
            var headers = new List<string> { "Client", "Chambre", "Arrivée", "Départ", "État", "Montant" };
            var rows = reservations.Select(r => new List<string>
            {
                r.Client?.Nom ?? "",
                r.Chambre?.Numero ?? "",
                r.DateArrivee.ToString("dd/MM/yyyy"),
                r.DateDepart.ToString("dd/MM/yyyy"),
                r.Etat.ToString(),
                r.MontantTotal.ToString("C")
            }).ToList();

            var excel = ExportService.ExportToExcel("Liste des Réservations", headers, rows);
            return File(excel, "text/csv", $"reservations_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
