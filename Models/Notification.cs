namespace Ghotel.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string? Titre { get; set; }
        public string? Message { get; set; }
        public string? Type { get; set; } // "Probleme", "Maintenance", "Info"
        public int? ChambreId { get; set; }
        public int? ReservationId { get; set; }
        public string? UserId { get; set; } // Employé destinataire
        public bool Lue { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;

        public Chambre? Chambre { get; set; }
        public Reservation? Reservation { get; set; }
        public ApplicationUser? User { get; set; } // Relation avec l'employé
    }
}
