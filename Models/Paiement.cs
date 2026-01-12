namespace Ghotel.Models
{
    public class Paiement
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public decimal Montant { get; set; }
        public MethodePaiement Methode { get; set; }
        public DateTime DatePaiement { get; set; } = DateTime.Now;
        public string? Reference { get; set; }
        public string? EnregistreParUserId { get; set; } // Employé qui a enregistré le paiement

        public Reservation? Reservation { get; set; }
        public ApplicationUser? EnregistrePar { get; set; } // Relation avec l'employé
    }
}
