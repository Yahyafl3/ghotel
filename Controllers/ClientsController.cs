using Ghotel.Data;
using Ghotel.Models;
using Ghotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Admin,Receptionniste")]
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _context.Clients.ToListAsync();
            return View(clients);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.Add(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound();

            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(client);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClientExists(client.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }

        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var client = await _context.Clients.FirstOrDefaultAsync(m => m.Id == id);
            if (client == null)
                return NotFound();

            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Seul Admin peut supprimer
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ExportPdf()
        {
            var clients = await _context.Clients.ToListAsync();
            var headers = new List<string> { "Prénom", "Nom", "Email", "Téléphone", "Adresse" };
            var rows = clients.Select(c => new List<string>
            {
                c.Prenom ?? "",
                c.Nom ?? "",
                c.Email ?? "",
                c.Telephone ?? "",
                c.Adresse ?? ""
            }).ToList();

            var pdf = ExportService.ExportToPdf("Liste des Clients", headers, rows);
            return File(pdf, "application/pdf", $"clients_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        public async Task<IActionResult> ExportExcel()
        {
            var clients = await _context.Clients.ToListAsync();
            var headers = new List<string> { "Prénom", "Nom", "Email", "Téléphone", "Adresse" };
            var rows = clients.Select(c => new List<string>
            {
                c.Prenom ?? "",
                c.Nom ?? "",
                c.Email ?? "",
                c.Telephone ?? "",
                c.Adresse ?? ""
            }).ToList();

            var excel = ExportService.ExportToExcel("Liste des Clients", headers, rows);
            return File(excel, "text/csv", $"clients_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        private bool ClientExists(int id)
        {
            return _context.Clients.Any(e => e.Id == id);
        }
    }
}
