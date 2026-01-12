namespace Ghotel.Models
{
    public class Chambre
    {
        public int Id { get; set; }
        public string? Numero { get; set; }
        public int NombreLits { get; set; }
        public decimal PrixParNuit { get; set; }
        public EtatChambre Etat { get; set; }
        public string? Description { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;

        public ICollection<Reservation>? Reservations { get; set; }
    }
}
