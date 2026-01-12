# 6. GESTION DES DONNÉES

## 6.1 Modèle de Données

### 6.1.1 Schéma Relationnel

```
┌─────────────────┐
│ ApplicationUser │
│─────────────────│
│ Id (PK)         │
│ UserName        │
│ Email           │
│ Prenom          │
│ Nom             │
└────────┬────────┘
         │
         │ 1:N (CreeParUserId)
         │
┌────────▼────────┐         ┌─────────────┐
│ Reservation     │ N:1     │   Client    │
│─────────────────│◄────────│─────────────│
│ Id (PK)         │         │ Id (PK)     │
│ ClientId (FK)   │         │ Prenom      │
│ ChambreId (FK)  │         │ Nom         │
│ DateArrivee     │         │ Email       │
│ DateDepart      │         │ Telephone   │
│ Etat            │         │ Adresse     │
│ MontantTotal    │         └─────────────┘
│ CreeParUserId   │
└────┬────┬───────┘
     │    │
     │    │ N:1
     │    │
     │    ▼
     │  ┌─────────────┐
     │  │   Chambre   │
     │  │─────────────│
     │  │ Id (PK)     │
     │  │ Numero      │
     │  │ NombreLits  │
     │  │ PrixParNuit │
     │  │ Etat        │
     │  └─────────────┘
     │
     │ 1:1
     ▼
┌─────────────────┐
│    Facture      │
│─────────────────│
│ Id (PK)         │
│ ReservationId   │
│ Numero          │
│ MontantTotal    │
│ MontantPaye     │
│ MontantRestant  │
└─────────────────┘

     │ 1:N
     ▼
┌─────────────────┐
│    Paiement     │
│─────────────────│
│ Id (PK)         │
│ ReservationId   │
│ Montant         │
│ Methode         │
│ DatePaiement    │
│ Reference       │
└─────────────────┘
```

### 6.1.2 Relations Entre Entités

**Relations One-to-Many (1-N) :**
1. Client → Reservations : Un client peut avoir plusieurs réservations
2. Chambre → Reservations : Une chambre peut avoir plusieurs réservations
3. Reservation → Paiements : Une réservation peut avoir plusieurs paiements
4. ApplicationUser → Reservations : Un utilisateur peut créer plusieurs réservations
5. ApplicationUser → Paiements : Un utilisateur peut enregistrer plusieurs paiements

**Relations One-to-One (1-1) :**
1. Reservation → Facture : Une réservation a une seule facture

**Contraintes d'Intégrité :**
- Clés primaires (PK) : Identifiants uniques auto-incrémentés
- Clés étrangères (FK) : Références vers d'autres tables
- Cascade Delete : Suppression en cascade des entités liées
- Nullable : Certaines relations sont optionnelles (ChambreId dans Notification)

## 6.2 Connexion à la Base de Données

### 6.2.1 Configuration (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=LAPTOP-2GE1700M\\SQLEXPRESS;Database=Ghotel;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**Paramètres de connexion :**
- **Server** : Instance SQL Server locale
- **Database** : Nom de la base de données (Ghotel)
- **Trusted_Connection** : Authentification Windows
- **MultipleActiveResultSets** : Permet plusieurs requêtes simultanées
- **TrustServerCertificate** : Accepte le certificat SSL auto-signé

### 6.2.2 Configuration dans Program.cs

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

**Injection de dépendances :**
- Le contexte est enregistré comme service
- Disponible dans tous les contrôleurs via le constructeur
- Gestion automatique du cycle de vie (scope)

## 6.3 ORM - Entity Framework Core

### 6.3.1 ApplicationDbContext

**Fichier :** `Data/ApplicationDbContext.cs`

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Chambre> Chambres { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Paiement> Paiements { get; set; }
    public DbSet<Facture> Factures { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configuration des relations et contraintes
        // ...
    }
}
```

**Rôle du DbContext :**
- Représente une session avec la base de données
- Permet de faire des requêtes LINQ
- Gère le suivi des modifications (Change Tracking)
- Enregistre les modifications dans la base de données

### 6.3.2 Migrations

**Concept :** Les migrations permettent de versionner le schéma de la base de données

**Migrations créées :**
1. **InitialCreate** (16/12/2024) : Création initiale des tables
2. **AddNotifications** (28/12/2024) : Ajout de la table Notifications
3. **AjoutRelationsAudit** (31/12/2024) : Ajout des champs d'audit (CreeParUserId, EnregistreParUserId)

**Commandes utilisées :**
```bash
# Créer une migration
dotnet ef migrations add NomDeLaMigration

# Appliquer les migrations
dotnet ef database update

# Annuler la dernière migration
dotnet ef migrations remove
```

**Avantages :**
- Historique des modifications du schéma
- Déploiement automatisé
- Rollback possible
- Travail en équipe facilité

### 6.3.3 Initialisation de la Base de Données

**Fichier :** `Data/DbInitializer.cs`

**Rôle :** Initialiser la base de données avec des données de test

**Processus :**
1. Appliquer les migrations automatiquement
2. Créer les rôles (Admin, Réceptionniste, PersonnelEntretien, Client)
3. Créer un utilisateur administrateur par défaut
4. Ajouter des chambres de test
5. Ajouter des clients de test

**Appel dans Program.cs :**
```csharp
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.InitializeAsync(services);
}
```

## 6.4 Opérations CRUD

### 6.4.1 Create (Créer)

**Exemple : Créer une réservation**

```csharp
[HttpPost]
public async Task<IActionResult> Create(Reservation reservation)
{
    if (ModelState.IsValid)
    {
        // Ajouter l'entité au contexte
        _context.Add(reservation);
        
        // Enregistrer dans la base de données
        await _context.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }
    return View(reservation);
}
```

**Étapes :**
1. Valider les données (ModelState)
2. Ajouter l'entité au DbSet
3. Appeler SaveChangesAsync() pour persister
4. Rediriger vers la liste

### 6.4.2 Read (Lire)

**Exemple : Lire toutes les réservations avec relations**

```csharp
public async Task<IActionResult> Index()
{
    var reservations = await _context.Reservations
        .Include(r => r.Client)      // Charger le client
        .Include(r => r.Chambre)     // Charger la chambre
        .ToListAsync();              // Exécuter la requête
        
    return View(reservations);
}
```

**Méthodes LINQ courantes :**
- `ToListAsync()` : Récupérer tous les éléments
- `FirstOrDefaultAsync()` : Récupérer le premier élément ou null
- `FindAsync(id)` : Récupérer par clé primaire
- `Where()` : Filtrer les résultats
- `OrderBy()` : Trier les résultats
- `Include()` : Charger les relations (Eager Loading)

### 6.4.3 Update (Modifier)

**Exemple : Modifier une chambre**

```csharp
[HttpPost]
public async Task<IActionResult> Edit(int id, Chambre chambre)
{
    if (id != chambre.Id)
        return NotFound();
        
    if (ModelState.IsValid)
    {
        try
        {
            // Marquer l'entité comme modifiée
            _context.Update(chambre);
            
            // Enregistrer les modifications
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Gérer les conflits de concurrence
            if (!ChambreExists(chambre.Id))
                return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }
    return View(chambre);
}
```

**Étapes :**
1. Vérifier que l'ID correspond
2. Valider les données
3. Marquer l'entité comme modifiée
4. Enregistrer les modifications
5. Gérer les exceptions de concurrence

### 6.4.4 Delete (Supprimer)

**Exemple : Supprimer un client**

```csharp
[HttpPost, ActionName("Delete")]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    // Récupérer l'entité
    var client = await _context.Clients.FindAsync(id);
    
    if (client != null)
    {
        // Supprimer l'entité
        _context.Clients.Remove(client);
        
        // Enregistrer la suppression
        await _context.SaveChangesAsync();
    }
    
    return RedirectToAction(nameof(Index));
}
```

**Stratégies de suppression :**
- **Hard Delete** : Suppression physique de la base de données
- **Soft Delete** : Marquer comme supprimé (IsDeleted = true)
- **Cascade Delete** : Suppression automatique des entités liées

**Dans Ghotel :**
- Suppression physique pour les clients et chambres
- Annulation (soft delete) pour les réservations (Etat = Annulee)

## 6.5 Requêtes Avancées

### 6.5.1 Statistiques du Dashboard

```csharp
public async Task<IActionResult> Index()
{
    var model = new DashboardViewModel
    {
        TotalChambres = await _context.Chambres.CountAsync(),
        
        ChambresDisponibles = await _context.Chambres
            .CountAsync(c => c.Etat == EtatChambre.Disponible),
        
        RevenuMois = await _context.Reservations
            .Where(r => r.DateCreation.Month == DateTime.Now.Month 
                     && r.DateCreation.Year == DateTime.Now.Year)
            .SumAsync(r => r.MontantTotal),
        
        ReservationsRecentes = await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre)
            .OrderByDescending(r => r.DateCreation)
            .Take(5)
            .ToListAsync()
    };
    
    return View(model);
}
```

### 6.5.2 Vérification des Disponibilités

```csharp
var chevauchement = await _context.Reservations
    .Where(r => r.ChambreId == reservation.ChambreId
        && r.Etat != EtatReservation.Annulee
        && ((r.DateArrivee <= reservation.DateArrivee && reservation.DateArrivee < r.DateDepart)
            || (r.DateArrivee < reservation.DateDepart && reservation.DateDepart <= r.DateDepart)
            || (reservation.DateArrivee <= r.DateArrivee && r.DateDepart <= reservation.DateDepart)))
    .FirstOrDefaultAsync();

if (chevauchement != null)
{
    ModelState.AddModelError(string.Empty, "Cette chambre est déjà réservée pour ces dates");
}
```

**Logique :** Vérifie si les dates se chevauchent avec une réservation existante
