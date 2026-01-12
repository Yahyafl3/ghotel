using Ghotel.Data;
using Ghotel.Models;
using Ghotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Admin,Receptionniste,PersonnelEntretien")]
    public class ChambresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChambresController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var chambres = await _context.Chambres.ToListAsync();
            return View(chambres);
        }

        [Authorize(Roles = "Admin")] // Seul Admin peut créer
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Seul Admin peut créer
        public async Task<IActionResult> Create(Chambre chambre)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chambre);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chambre);
        }

        [Authorize(Roles = "Admin,Receptionniste,PersonnelEntretien")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var chambre = await _context.Chambres.FindAsync(id);
            if (chambre == null)
                return NotFound();

            return View(chambre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Receptionniste,PersonnelEntretien")]
        public async Task<IActionResult> Edit(int id, Chambre chambre, string? maintenanceMessage)
        {
            if (id != chambre.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingChambre = await _context.Chambres.FindAsync(id);
                    if (existingChambre == null)
                        return NotFound();

                    // Mettre à jour les propriétés
                    existingChambre.Numero = chambre.Numero;
                    existingChambre.NombreLits = chambre.NombreLits;
                    existingChambre.PrixParNuit = chambre.PrixParNuit;
                    existingChambre.Description = chambre.Description;
                    existingChambre.Etat = chambre.Etat;
                    
                    // Si l'état est changé en Maintenance et qu'un message est fourni
                    if (chambre.Etat == Models.EtatChambre.Maintenance && 
                        !string.IsNullOrEmpty(maintenanceMessage))
                    {
                        // Créer une notification pour l'admin
                        var notification = new Notification
                        {
                            Titre = $"Maintenance requise - Chambre {existingChambre.Numero}",
                            Message = $"{maintenanceMessage}\n\nSignalé par: {User.Identity?.Name}",
                            Type = "Maintenance",
                            ChambreId = id,
                            Lue = false,
                            DateCreation = DateTime.Now
                        };
                        _context.Notifications.Add(notification);
                    }

                    _context.Update(existingChambre);
                    await _context.SaveChangesAsync();
                    
                    TempData["Success"] = "Chambre mise à jour avec succès.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChambreExists(chambre.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(chambre);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var chambre = await _context.Chambres.FirstOrDefaultAsync(m => m.Id == id);
            if (chambre == null)
                return NotFound();

            return View(chambre);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chambre = await _context.Chambres.FindAsync(id);
            if (chambre != null)
            {
                _context.Chambres.Remove(chambre);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportPdf()
        {
            var chambres = await _context.Chambres.ToListAsync();
            var headers = new List<string> { "Numéro", "Lits", "Prix/Nuit", "État", "Description" };
            var rows = chambres.Select(c => new List<string>
            {
                c.Numero ?? "",
                c.NombreLits.ToString(),
                c.PrixParNuit.ToString("C"),
                c.Etat.ToString(),
                c.Description ?? ""
            }).ToList();

            var pdf = ExportService.ExportToPdf("Liste des Chambres", headers, rows);
            return File(pdf, "application/pdf", $"chambres_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        public async Task<IActionResult> ExportExcel()
        {
            var chambres = await _context.Chambres.ToListAsync();
            var headers = new List<string> { "Numéro", "Lits", "Prix/Nuit", "État", "Description" };
            var rows = chambres.Select(c => new List<string>
            {
                c.Numero ?? "",
                c.NombreLits.ToString(),
                c.PrixParNuit.ToString("C"),
                c.Etat.ToString(),
                c.Description ?? ""
            }).ToList();

            var excel = ExportService.ExportToExcel("Liste des Chambres", headers, rows);
            return File(excel, "text/csv", $"chambres_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportProblem(int id, string? description)
        {
            var chambre = await _context.Chambres.FindAsync(id);
            if (chambre != null)
            {
                // Mettre la chambre en MAINTENANCE
                chambre.Etat = Models.EtatChambre.Maintenance;
                _context.Update(chambre);

                // Créer une notification pour l'admin
                var notification = new Notification
                {
                    Titre = $"Problème détecté - Chambre {chambre.Numero}",
                    Message = description ?? "Un problème a été détecté dans cette chambre",
                    Type = "Probleme",
                    ChambreId = id,
                    Lue = false
                };
                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRepaired(int id)
        {
            var chambre = await _context.Chambres.FindAsync(id);
            if (chambre != null)
            {
                // Mettre la chambre en DISPONIBLE
                chambre.Etat = Models.EtatChambre.Disponible;
                _context.Update(chambre);

                // Créer une notification
                var notification = new Notification
                {
                    Titre = $"Réparation terminée - Chambre {chambre.Numero}",
                    Message = "La chambre est maintenant disponible",
                    Type = "Info",
                    ChambreId = id,
                    Lue = false
                };
                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ChambreExists(int id)
        {
            return _context.Chambres.Any(e => e.Id == id);
        }
    }
}
