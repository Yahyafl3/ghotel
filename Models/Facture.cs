namespace Ghotel.Models
{
    public class Facture
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public string? Numero { get; set; }
        public decimal MontantTotal { get; set; }
        public decimal MontantPaye { get; set; }
        public decimal MontantRestant { get; set; }
        public DateTime DateFacture { get; set; } = DateTime.Now;
        public DateTime? DateEcheance { get; set; }

        public Reservation? Reservation { get; set; }
    }
}
