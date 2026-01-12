namespace Ghotel.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ChambreId { get; set; }
        public DateTime DateArrivee { get; set; }
        public DateTime DateDepart { get; set; }
        public EtatReservation Etat { get; set; }
        public decimal MontantTotal { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public string? CreeParUserId { get; set; } // Employé qui a créé la réservation

        public Client? Client { get; set; }
        public Chambre? Chambre { get; set; }
        public ICollection<Paiement>? Paiements { get; set; }
        public Facture? Facture { get; set; }
        public ApplicationUser? CreePar { get; set; } // Relation avec l'employé
    }
}
