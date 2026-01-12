using Microsoft.AspNetCore.Identity;

namespace Ghotel.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Prenom { get; set; }
        public string? Nom { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Relations inverses pour l'audit
        public ICollection<Notification>? Notifications { get; set; }
        public ICollection<Reservation>? ReservationsCreees { get; set; }
        public ICollection<Paiement>? PaiementsEnregistres { get; set; }
    }
}
