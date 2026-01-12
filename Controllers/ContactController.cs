using Ghotel.Data;
using Ghotel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(string nom, string email, string telephone, string message)
        {
            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(message))
            {
                ModelState.AddModelError(string.Empty, "Veuillez remplir tous les champs");
                return View("Index");
            }

            // Ici tu peux envoyer un email ou sauvegarder le message
            // Pour l'instant, on affiche juste un message de succès
            ViewBag.Success = true;
            ViewBag.Message = "Merci ! Nous vous rappellerons bientôt.";

            return View("Index");
        }

        public async Task<IActionResult> Disponibilites()
        {
            var chambres = await _context.Chambres.ToListAsync();
            return View(chambres);
        }
    }
}
