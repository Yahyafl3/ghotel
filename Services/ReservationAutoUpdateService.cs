using Ghotel.Data;
using Ghotel.Models;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Services
{
    public class ReservationAutoUpdateService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ReservationAutoUpdateService> _logger;

        public ReservationAutoUpdateService(
            IServiceProvider serviceProvider,
            ILogger<ReservationAutoUpdateService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Service de mise à jour automatique des réservations démarré");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateReservations();
                    
                    // Vérifier toutes les 1 minute
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erreur lors de la mise à jour automatique des réservations");
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
        }

        private async Task UpdateReservations()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var now = DateTime.Now;

            // Trouver les réservations confirmées dont la date de départ est passée
            var reservationsToComplete = await context.Reservations
                .Include(r => r.Chambre)
                .Where(r => r.Etat == EtatReservation.Confirmee && r.DateDepart <= now)
                .ToListAsync();

            foreach (var reservation in reservationsToComplete)
            {
                _logger.LogInformation($"Mise à jour automatique de la réservation {reservation.Id} - Chambre {reservation.Chambre?.Numero}");

                // Marquer la réservation comme terminée
                reservation.Etat = EtatReservation.Completee;
                context.Update(reservation);

                // Mettre la chambre en nettoyage
                if (reservation.Chambre != null)
                {
                    reservation.Chambre.Etat = EtatChambre.Nettoyage;
                    context.Update(reservation.Chambre);

                    // Créer une notification pour le personnel d'entretien
                    var notification = new Notification
                    {
                        Titre = $"Nettoyage requis - Chambre {reservation.Chambre.Numero}",
                        Message = $"La réservation est terminée. La chambre doit être nettoyée.",
                        Type = "Nettoyage",
                        ChambreId = reservation.ChambreId,
                        Lue = false,
                        DateCreation = DateTime.Now
                    };
                    context.Notifications.Add(notification);
                }
            }

            // Trouver les réservations en cours dont la date de départ est passée
            var reservationsEnCoursToComplete = await context.Reservations
                .Include(r => r.Chambre)
                .Where(r => r.Etat == EtatReservation.EnCours && r.DateDepart <= now)
                .ToListAsync();

            foreach (var reservation in reservationsEnCoursToComplete)
            {
                _logger.LogInformation($"Mise à jour automatique de la réservation en cours {reservation.Id} - Chambre {reservation.Chambre?.Numero}");

                // Marquer la réservation comme terminée
                reservation.Etat = EtatReservation.Completee;
                context.Update(reservation);

                // Mettre la chambre en nettoyage
                if (reservation.Chambre != null)
                {
                    reservation.Chambre.Etat = EtatChambre.Nettoyage;
                    context.Update(reservation.Chambre);

                    // Créer une notification
                    var notification = new Notification
                    {
                        Titre = $"Nettoyage requis - Chambre {reservation.Chambre.Numero}",
                        Message = $"Le client est parti. La chambre doit être nettoyée.",
                        Type = "Nettoyage",
                        ChambreId = reservation.ChambreId,
                        Lue = false,
                        DateCreation = DateTime.Now
                    };
                    context.Notifications.Add(notification);
                }
            }

            if (reservationsToComplete.Any() || reservationsEnCoursToComplete.Any())
            {
                await context.SaveChangesAsync();
                _logger.LogInformation($"{reservationsToComplete.Count + reservationsEnCoursToComplete.Count} réservation(s) mise(s) à jour automatiquement");
            }
        }
    }
}
