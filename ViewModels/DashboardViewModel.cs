using Ghotel.Models;

namespace Ghotel.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalChambres { get; set; }
        public int ChambresDisponibles { get; set; }
        public int ChambresOccupees { get; set; }
        public int TotalClients { get; set; }
        public int TotalReservations { get; set; }
        public int ReservationsConfirmees { get; set; }
        public decimal RevenuTotal { get; set; }
        public decimal RevenuMois { get; set; }

        public List<Reservation>? ReservationsRecentes { get; set; }
        public List<Chambre>? ChambresEnMaintenance { get; set; }
        public List<Paiement>? PaiementsRecents { get; set; }

        // Données pour les graphiques
        public Dictionary<string, decimal>? RevenusMensuels { get; set; }
        public Dictionary<string, int>? ReservationsParMois { get; set; }
        public Dictionary<string, int>? OccupationParJour { get; set; }

        // Statistiques de facturation
        public int TotalFactures { get; set; }
        public int FacturesPayees { get; set; }
        public int FacturesImpayees { get; set; }
        public decimal MontantTotalFactures { get; set; }
        public decimal MontantPaye { get; set; }
        public decimal MontantRestant { get; set; }
    }
}
