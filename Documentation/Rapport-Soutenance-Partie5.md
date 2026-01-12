# 7. FONCTIONNALITÉS PRINCIPALES

## 7.1 Authentification et Gestion des Utilisateurs

### 7.1.1 Connexion (Login)

**Contrôleur :** `AccountController.cs`

**Flux utilisateur :**
1. L'utilisateur accède à `/Account/Login`
2. Saisit son email et mot de passe
3. Le système vérifie les identifiants avec ASP.NET Identity
4. Si valide, l'utilisateur est redirigé selon son rôle :
   - Admin → Dashboard administrateur
   - Réceptionniste → Dashboard réceptionniste
   - Personnel Entretien → Dashboard maintenance

**Code clé :**
```csharp
[HttpPost]
public async Task<IActionResult> Login(LoginViewModel model)
{
    var result = await _signInManager.PasswordSignInAsync(
        model.Email, model.Password, model.RememberMe, false);
    
    if (result.Succeeded)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        var roles = await _userManager.GetRolesAsync(user);
        
        if (roles.Contains("Admin"))
            return RedirectToAction("Index", "Dashboard");
        else if (roles.Contains("Receptionniste"))
            return RedirectToAction("Index", "ReceptionistDashboard");
        // ...
    }
}
```

### 7.1.2 Gestion des Utilisateurs (Admin uniquement)

**Contrôleur :** `UsersController.cs`

**Fonctionnalités :**
- **Créer un utilisateur** : Saisir prénom, nom, email, mot de passe et attribuer un rôle
- **Modifier un utilisateur** : Changer les informations et le rôle
- **Supprimer un utilisateur** : Retirer un utilisateur du système
- **Consulter les utilisateurs** : Liste avec leurs rôles

**Sécurité :**
```csharp
[Authorize(Roles = "Admin")]  // Seul l'admin peut accéder
public class UsersController : Controller
{
    // ...
}
```

---

## 7.2 Gestion des Chambres

### 7.2.1 CRUD des Chambres

**Contrôleur :** `ChambresController.cs`

**Opérations :**
1. **Créer** : Ajouter une nouvelle chambre (Admin uniquement)
2. **Lire** : Consulter la liste des chambres (tous les rôles)
3. **Modifier** : Changer les informations ou l'état (Admin, Réceptionniste, Personnel Entretien)
4. **Supprimer** : Retirer une chambre (Admin uniquement)

**États des chambres :**
- **Disponible** : Prête à être réservée
- **Reservee** : Réservée mais pas encore occupée
- **Occupee** : Actuellement occupée par un client
- **Nettoyage** : En cours de nettoyage après un départ
- **Maintenance** : Nécessite une réparation

### 7.2.2 Signalement de Problèmes

**Flux utilisateur (Personnel Entretien) :**
1. Accéder à la liste des chambres
2. Cliquer sur "Signaler un problème" pour une chambre
3. Saisir une description du problème
4. Le système :
   - Change l'état de la chambre en "Maintenance"
   - Crée une notification pour l'administrateur
   - Enregistre la date et l'utilisateur

**Code clé :**
```csharp
[HttpPost]
public async Task<IActionResult> ReportProblem(int id, string? description)
{
    var chambre = await _context.Chambres.FindAsync(id);
    if (chambre != null)
    {
        chambre.Etat = EtatChambre.Maintenance;
        _context.Update(chambre);
        
        var notification = new Notification
        {
            Titre = $"Problème détecté - Chambre {chambre.Numero}",
            Message = description ?? "Un problème a été détecté",
            Type = "Probleme",
            ChambreId = id,
            Lue = false
        };
        _context.Notifications.Add(notification);
        
        await _context.SaveChangesAsync();
    }
    return RedirectToAction(nameof(Index));
}
```

---

## 7.3 Gestion des Réservations

### 7.3.1 Créer une Réservation

**Contrôleur :** `ReservationsController.cs`

**Flux utilisateur (Réceptionniste) :**
1. Cliquer sur "Créer une réservation"
2. Sélectionner un client (ou en créer un nouveau)
3. Sélectionner une chambre disponible
4. Choisir les dates d'arrivée et de départ
5. Le système :
   - Vérifie qu'il n'y a pas de chevauchement avec d'autres réservations
   - Calcule automatiquement le montant total (durée × prix par nuit)
   - Crée la réservation avec l'état "Confirmee"
   - Change l'état de la chambre en "Reservee"
   - Génère automatiquement une facture

**Vérification des disponibilités :**
```csharp
var chevauchement = await _context.Reservations
    .Where(r => r.ChambreId == reservation.ChambreId
        && r.Etat != EtatReservation.Annulee
        && /* logique de chevauchement de dates */)
    .FirstOrDefaultAsync();

if (chevauchement != null)
{
    ModelState.AddModelError(string.Empty, 
        "Cette chambre est déjà réservée pour ces dates");
    return View(reservation);
}
```

**Calcul automatique du montant :**
```csharp
var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
var duree = (reservation.DateDepart - reservation.DateArrivee).Days;
if (duree == 0) duree = 1;
reservation.MontantTotal = duree * chambre.PrixParNuit;
```

### 7.3.2 Check-in (Arrivée du Client)

**Flux utilisateur :**
1. Le client arrive à l'hôtel
2. Le réceptionniste clique sur "Check-in" pour la réservation
3. Le système :
   - Change l'état de la réservation en "EnCours"
   - Change l'état de la chambre en "Occupee"

**Code :**
```csharp
[HttpPost]
public async Task<IActionResult> CheckIn(int id)
{
    var reservation = await _context.Reservations.FindAsync(id);
    if (reservation != null)
    {
        reservation.Etat = EtatReservation.EnCours;
        _context.Update(reservation);
        
        var chambre = await _context.Chambres.FindAsync(reservation.ChambreId);
        if (chambre != null)
        {
            chambre.Etat = EtatChambre.Occupee;
            _context.Update(chambre);
        }
        
        await _context.SaveChangesAsync();
    }
    return RedirectToAction(nameof(Index));
}
```

### 7.3.3 Check-out (Départ du Client)

**Flux utilisateur :**
1. Le client quitte l'hôtel
2. Le réceptionniste clique sur "Check-out"
3. Le système :
   - Change l'état de la réservation en "Completee"
   - Change l'état de la chambre en "Nettoyage"

### 7.3.4 Annulation de Réservation

**Flux utilisateur (Admin uniquement) :**
1. Cliquer sur "Annuler" pour une réservation
2. Confirmer l'annulation
3. Le système :
   - Change l'état de la réservation en "Annulee"
   - Libère la chambre (état "Disponible")

### 7.3.5 Mise à Jour Automatique des Réservations

**Service :** `ReservationAutoUpdateService.cs`

**Fonctionnement :**
- Service en arrière-plan (Hosted Service)
- S'exécute toutes les minutes
- Vérifie les réservations expirées (date de départ dépassée)
- Change automatiquement leur état en "Completee"
- Change l'état des chambres en "Nettoyage"

**Code clé :**
```csharp
public class ReservationAutoUpdateService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Vérifier toutes les minutes
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            
            // Récupérer les réservations expirées
            var reservationsExpirees = await _context.Reservations
                .Where(r => r.DateDepart < DateTime.Now 
                         && r.Etat == EtatReservation.Confirmee)
                .ToListAsync();
            
            // Mettre à jour les états
            foreach (var reservation in reservationsExpirees)
            {
                reservation.Etat = EtatReservation.Completee;
                // Mettre la chambre en nettoyage
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
```

---

## 7.4 Gestion de la Facturation

### 7.4.1 Génération Automatique de Factures

**Déclencheur :** Lors de la création d'une réservation

**Processus :**
```csharp
// Après avoir créé la réservation
var facture = new Facture
{
    ReservationId = reservation.Id,
    Numero = "FAC-" + DateTime.Now.Ticks,
    MontantTotal = reservation.MontantTotal,
    MontantPaye = 0,
    MontantRestant = reservation.MontantTotal,
    DateFacture = DateTime.Now,
    DateEcheance = reservation.DateDepart.AddDays(7)
};
_context.Factures.Add(facture);
await _context.SaveChangesAsync();
```

### 7.4.2 Enregistrement des Paiements

**Contrôleur :** `PaiementsController.cs`

**Flux utilisateur (Réceptionniste) :**
1. Accéder aux détails d'une facture
2. Cliquer sur "Enregistrer un paiement"
3. Saisir :
   - Montant du paiement
   - Méthode de paiement (Carte, Virement, Espèces, Chèque)
   - Référence (optionnel)
4. Le système :
   - Crée un enregistrement de paiement
   - Met à jour la facture (MontantPaye, MontantRestant)
   - Enregistre qui a effectué l'opération (traçabilité)

**Code clé :**
```csharp
[HttpPost]
public async Task<IActionResult> Create(int factureId, decimal montant, 
    MethodePaiement methode, string? reference)
{
    var facture = await _context.Factures
        .Include(f => f.Reservation)
        .FirstOrDefaultAsync(f => f.Id == factureId);
    
    if (montant <= 0 || montant > facture.MontantRestant)
    {
        TempData["Error"] = "Montant invalide.";
        return RedirectToAction("Details", "Facturation", new { id = factureId });
    }
    
    var paiement = new Paiement
    {
        ReservationId = facture.ReservationId,
        Montant = montant,
        Methode = methode,
        Reference = reference,
        DatePaiement = DateTime.Now,
        EnregistreParUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
    };
    _context.Paiements.Add(paiement);
    
    facture.MontantPaye += montant;
    facture.MontantRestant -= montant;
    _context.Update(facture);
    
    await _context.SaveChangesAsync();
    
    TempData["Success"] = $"Paiement de {montant:C} enregistré avec succès !";
    return RedirectToAction("Details", "Facturation", new { id = factureId });
}
```

### 7.4.3 Export PDF des Factures

**Service :** `ExportService.cs`

**Fonctionnalité :** Génération de factures PDF professionnelles

**Contenu du PDF :**
- Logo de l'hôtel
- Informations de l'hôtel
- Numéro de facture
- Informations du client
- Détails de la réservation (chambre, dates, durée)
- Montant total, montant payé, montant restant
- Historique des paiements
- Date de génération

**Utilisation :**
```csharp
var pdf = ExportService.ExportToPdf("Facture", headers, rows);
return File(pdf, "application/pdf", $"facture_{facture.Numero}.pdf");
```

---

## 7.5 Système de Notifications

### 7.5.1 Types de Notifications

1. **Maintenance** : Problème signalé sur une chambre
2. **Info** : Informations générales
3. **Probleme** : Problème détecté

### 7.5.2 Création de Notifications

**Déclencheurs :**
- Personnel d'entretien signale un problème
- Chambre marquée comme réparée
- Événements système

**Exemple :**
```csharp
var notification = new Notification
{
    Titre = $"Maintenance requise - Chambre {chambre.Numero}",
    Message = $"{description}\n\nSignalé par: {User.Identity?.Name}",
    Type = "Maintenance",
    ChambreId = chambre.Id,
    Lue = false,
    DateCreation = DateTime.Now
};
_context.Notifications.Add(notification);
```

### 7.5.3 Gestion des Notifications (Admin)

**Contrôleur :** `NotificationsController.cs`

**Actions disponibles :**
- **Consulter** : Liste de toutes les notifications
- **Marquer comme lue** : Marquer une notification comme lue
- **Résoudre maintenance** : Marquer le problème comme résolu et remettre la chambre en "Disponible"
- **Supprimer** : Supprimer une notification

---

## 7.6 Tableaux de Bord

### 7.6.1 Dashboard Administrateur

**Contrôleur :** `DashboardController.cs`

**Statistiques affichées :**
- Nombre total de chambres
- Chambres disponibles / occupées
- Nombre total de clients
- Nombre total de réservations
- Revenus total et mensuel
- Graphiques d'évolution des revenus (6 derniers mois)
- Graphiques des réservations par mois
- Statistiques de facturation (payées, impayées)
- Liste des réservations récentes
- Liste des chambres en maintenance
- Liste des paiements récents

**Calcul des statistiques :**
```csharp
var model = new DashboardViewModel
{
    TotalChambres = await _context.Chambres.CountAsync(),
    ChambresDisponibles = await _context.Chambres
        .CountAsync(c => c.Etat == EtatChambre.Disponible),
    RevenuTotal = await _context.Reservations.SumAsync(r => r.MontantTotal),
    // ...
};
```

### 7.6.2 Dashboard Réceptionniste

**Fonctionnalités :**
- Vue simplifiée des réservations du jour
- Chambres disponibles
- Check-ins et check-outs à effectuer
- Accès rapide aux fonctions de réservation

### 7.6.3 Dashboard Personnel Entretien

**Fonctionnalités :**
- Liste des chambres en nettoyage
- Liste des chambres en maintenance
- Notifications à traiter
- Accès rapide pour changer l'état des chambres
