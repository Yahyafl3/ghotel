using Ghotel.Data;
using Ghotel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var notifications = await _context.Notifications
                .Include(n => n.Chambre)
                .Include(n => n.Reservation)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
            
            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification != null)
            {
                notification.Lue = true;
                _context.Update(notification);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveMaintenance(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification != null && notification.ChambreId.HasValue)
            {
                var chambre = await _context.Chambres.FindAsync(notification.ChambreId);
                if (chambre != null)
                {
                    // Mettre la chambre en DISPONIBLE
                    chambre.Etat = EtatChambre.Disponible;
                    _context.Update(chambre);

                    // Marquer la notification comme lue
                    notification.Lue = true;
                    _context.Update(notification);

                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Maintenance de la chambre {chambre.Numero} marquée comme résolue.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Notification supprimée.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
