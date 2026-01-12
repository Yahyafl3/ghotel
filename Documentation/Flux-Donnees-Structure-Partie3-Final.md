## 2.7 Dossier Services/

**Rôle :** Logique métier réutilisable et services transversaux

**Nombre de fichiers :** 2 fichiers

**Flux de données :**
```
Controller → Service → Traitement → Retour au Controller
```

### ReservationAutoUpdateService.cs
**Type :** Hosted Service (service en arrière-plan)

**Rôle :** Mise à jour automatique des réservations expirées

**Flux de données :**
```
1. Démarrage de l'application
2. Service s'exécute en arrière-plan
3. Toutes les minutes :
   → Récupération des réservations expirées
   → Pour chaque réservation :
      • Etat = Completee
      • Chambre.Etat = Nettoyage
   → SaveChangesAsync()
4. Boucle infinie jusqu'à l'arrêt de l'application
```

**Code simplifié :**
```csharp
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (!stoppingToken.IsCancellationRequested)
    {
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        
        var reservationsExpirees = await _context.Reservations
            .Where(r => r.DateDepart < DateTime.Now 
                     && r.Etat == EtatReservation.Confirmee)
            .ToListAsync();
        
        foreach (var reservation in reservationsExpirees)
        {
            reservation.Etat = EtatReservation.Completee;
            // Mise à jour de la chambre
        }
        
        await _context.SaveChangesAsync();
    }
}
```

### ExportService.cs
**Type :** Service statique

**Rôle :** Génération de fichiers PDF et Excel

**Flux de données :**
```
1. Controller appelle ExportService.ExportToPdf()
2. Service :
   → Crée un document PDF
   → Ajoute le logo
   → Crée un tableau
   → Remplit avec les données
   → Génère le fichier en mémoire
3. Retourne byte[]
4. Controller retourne File(pdf, "application/pdf", filename)
5. Navigateur télécharge le PDF
```

**Utilisation :**
```csharp
public async Task<IActionResult> ExportPdf()
{
    var chambres = await _context.Chambres.ToListAsync();
    var headers = new List<string> { "Numéro", "Lits", "Prix", "État" };
    var rows = chambres.Select(c => new List<string>
    {
        c.Numero,
        c.NombreLits.ToString(),
        c.PrixParNuit.ToString("C"),
        c.Etat.ToString()
    }).ToList();
    
    var pdf = ExportService.ExportToPdf("Chambres", headers, rows);
    return File(pdf, "application/pdf", "chambres.pdf");
}
```

---

## 2.8 Dossier Migrations/

**Rôle :** Historique des modifications du schéma de base de données

**Nombre de fichiers :** 7 fichiers (3 migrations + snapshots)

**Flux de données :**
```
Développement → Modification du modèle → Création de migration → 
Application de migration → Mise à jour de la base de données
```

### Processus de Migration

**1. Modification du modèle :**
```csharp
// Ajout d'une propriété dans Reservation.cs
public string? CreeParUserId { get; set; }
```

**2. Création de la migration :**
```bash
dotnet ef migrations add AjoutRelationsAudit
```

**3. Génération des fichiers :**
- `20251231002239_AjoutRelationsAudit.cs` : Code de migration
- `20251231002239_AjoutRelationsAudit.Designer.cs` : Métadonnées
- `ApplicationDbContextModelSnapshot.cs` : État actuel du modèle

**4. Application de la migration :**
```bash
dotnet ef database update
```

**5. Exécution SQL :**
```sql
ALTER TABLE [Reservations] ADD [CreeParUserId] nvarchar(450) NULL;
ALTER TABLE [Reservations] ADD CONSTRAINT [FK_Reservations_AspNetUsers_CreeParUserId] 
    FOREIGN KEY ([CreeParUserId]) REFERENCES [AspNetUsers] ([Id]);
```

### Migrations Créées

1. **InitialCreate** (16/12/2024)
   - Création de toutes les tables
   - Définition des relations
   - Contraintes d'intégrité

2. **AddNotifications** (28/12/2024)
   - Ajout de la table Notifications
   - Relations avec Chambres et Reservations

3. **AjoutRelationsAudit** (31/12/2024)
   - Ajout des champs d'audit
   - Relations avec ApplicationUser

---

## 2.9 Dossier wwwroot/

**Rôle :** Ressources statiques (CSS, JavaScript, images)

**Structure :**
```
wwwroot/
├── css/
│   ├── site.css
│   ├── ghotel-modern.css
│   ├── tables-modern.css
│   └── assistant.css
├── js/
│   ├── site.js
│   └── assistant.js
├── lib/
│   ├── bootstrap/
│   ├── jquery/
│   └── jquery-validation/
└── image/
    ├── logo.png
    └── 12.jpg (background)
```

**Flux de données :**
```
Navigateur → Requête de ressource statique → 
IIS/Kestrel → Fichier statique → Navigateur
```

### Fichiers CSS

**ghotel-modern.css**
- Styles personnalisés pour l'application
- Thème bleu cohérent
- Animations et transitions

**tables-modern.css**
- Styles pour les tableaux
- Effets hover
- Design responsive

### Fichiers JavaScript

**site.js**
- Scripts généraux de l'application
- Gestion des événements
- Validation côté client

---

# 3. FLUX DE DONNÉES PAR FONCTIONNALITÉ

## 3.1 Création d'une Réservation (Flux Complet)

```
┌─────────────────────────────────────────────────────────────┐
│ 1. UTILISATEUR (Réceptionniste)                             │
│    Clique sur "Créer une réservation"                       │
└────────────────────────┬────────────────────────────────────┘
                         │ GET /Reservations/Create
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 2. CONTROLLER (ReservationsController)                      │
│    public async Task<IActionResult> Create()                │
│    {                                                         │
│        var clients = await _context.Clients.ToListAsync();  │
│        var chambres = await _context.Chambres.ToListAsync();│
│        ViewData["ClientId"] = new SelectList(clients);      │
│        ViewData["ChambreId"] = new SelectList(chambres);    │
│        return View();                                        │
│    }                                                         │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 3. VIEW (Reservations/Create.cshtml)                        │
│    Affiche le formulaire avec :                             │
│    - Liste déroulante des clients                           │
│    - Liste déroulante des chambres                          │
│    - Champs de dates                                        │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 4. UTILISATEUR                                               │
│    Remplit le formulaire :                                   │
│    - Sélectionne client : "Jean Dupont"                     │
│    - Sélectionne chambre : "101"                            │
│    - Date arrivée : 2025-01-10                              │
│    - Date départ : 2025-01-15                               │
│    Clique sur "Enregistrer"                                 │
└────────────────────────┬────────────────────────────────────┘
                         │ POST /Reservations/Create
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 5. CONTROLLER (ReservationsController)                      │
│    [HttpPost]                                                │
│    public async Task<IActionResult> Create(Reservation r)   │
│    {                                                         │
│        // Validation                                         │
│        if (!ModelState.IsValid) return View(r);             │
│                                                              │
│        // Vérification des chevauchements                    │
│        var chevauchement = await VerifierDisponibilite();   │
│        if (chevauchement != null)                           │
│        {                                                     │
│            ModelState.AddModelError("", "Déjà réservée");   │
│            return View(r);                                   │
│        }                                                     │
│                                                              │
│        // Calcul du montant                                  │
│        var chambre = await _context.Chambres.FindAsync(r.ChambreId);│
│        var duree = (r.DateDepart - r.DateArrivee).Days;     │
│        r.MontantTotal = duree * chambre.PrixParNuit;        │
│                                                              │
│        // Enregistrement                                     │
│        _context.Add(r);                                      │
│        await _context.SaveChangesAsync();                    │
│                                                              │
│        // Création de la facture                             │
│        var facture = new Facture { ... };                   │
│        _context.Factures.Add(facture);                      │
│                                                              │
│        // Mise à jour de la chambre                          │
│        chambre.Etat = EtatChambre.Reservee;                 │
│        _context.Update(chambre);                             │
│                                                              │
│        await _context.SaveChangesAsync();                    │
│        return RedirectToAction(nameof(Index));              │
│    }                                                         │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 6. ENTITY FRAMEWORK CORE                                     │
│    Génère et exécute les requêtes SQL :                     │
│                                                              │
│    INSERT INTO Reservations (ClientId, ChambreId, ...)     │
│    VALUES (1, 2, ...);                                      │
│                                                              │
│    INSERT INTO Factures (ReservationId, Numero, ...)       │
│    VALUES (SCOPE_IDENTITY(), 'FAC-...', ...);              │
│                                                              │
│    UPDATE Chambres SET Etat = 1 WHERE Id = 2;              │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 7. SQL SERVER                                                │
│    Exécute les requêtes                                      │
│    Applique les contraintes d'intégrité                     │
│    Retourne les résultats                                    │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 8. REDIRECTION                                               │
│    RedirectToAction(nameof(Index))                          │
│    → GET /Reservations/Index                                │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 9. AFFICHAGE                                                 │
│    Liste des réservations avec la nouvelle réservation      │
│    Message de succès : "Réservation créée avec succès !"   │
└─────────────────────────────────────────────────────────────┘
```

---

## 3.2 Authentification (Flux Complet)

```
┌─────────────────────────────────────────────────────────────┐
│ 1. UTILISATEUR                                               │
│    Accède à l'application → Redirigé vers /Account/Login   │
└────────────────────────┬────────────────────────────────────┘
                         │ GET /Account/Login
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 2. CONTROLLER (AccountController)                           │
│    public IActionResult Login()                             │
│    {                                                         │
│        return View();                                        │
│    }                                                         │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 3. VIEW (Account/Login.cshtml)                              │
│    Affiche le formulaire de connexion                       │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 4. UTILISATEUR                                               │
│    Saisit :                                                  │
│    - Email : admin@ghotel.com                               │
│    - Password : Admin@123456                                │
│    Clique sur "Se connecter"                                │
└────────────────────────┬────────────────────────────────────┘
                         │ POST /Account/Login
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 5. CONTROLLER (AccountController)                           │
│    [HttpPost]                                                │
│    public async Task<IActionResult> Login(LoginViewModel m) │
│    {                                                         │
│        // Tentative de connexion                             │
│        var result = await _signInManager                     │
│            .PasswordSignInAsync(m.Email, m.Password, ...);  │
│                                                              │
│        if (result.Succeeded)                                 │
│        {                                                     │
│            // Récupération de l'utilisateur                  │
│            var user = await _userManager                     │
│                .FindByEmailAsync(m.Email);                   │
│                                                              │
│            // Récupération des rôles                         │
│            var roles = await _userManager                    │
│                .GetRolesAsync(user);                         │
│                                                              │
│            // Redirection selon le rôle                      │
│            if (roles.Contains("Admin"))                      │
│                return RedirectToAction("Index", "Dashboard");│
│            else if (roles.Contains("Receptionniste"))        │
│                return RedirectToAction("Index", "ReceptionistDashboard");│
│            // ...                                             │
│        }                                                     │
│        ModelState.AddModelError("", "Identifiants invalides");│
│        return View(m);                                       │
│    }                                                         │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 6. ASP.NET IDENTITY                                          │
│    - Récupère l'utilisateur de la base de données          │
│    - Vérifie le mot de passe haché                          │
│    - Crée un cookie d'authentification                       │
│    - Stocke les claims (Id, Email, Rôles)                   │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 7. REDIRECTION                                               │
│    Utilisateur redirigé vers son dashboard                  │
│    Cookie d'authentification envoyé au navigateur           │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ 8. REQUÊTES SUIVANTES                                        │
│    Toutes les requêtes incluent le cookie                   │
│    → Utilisateur authentifié automatiquement                │
│    → Accès aux ressources protégées                         │
└─────────────────────────────────────────────────────────────┘
```

---

# 4. RÉSUMÉ DES FLUX DE DONNÉES

## 4.1 Flux Général

**Lecture de données (GET) :**
```
Utilisateur → Controller → DbContext → EF Core → SQL Server
SQL Server → EF Core → DbContext → Controller → View → Utilisateur
```

**Écriture de données (POST) :**
```
Utilisateur → View (formulaire) → Controller → Validation →
DbContext → EF Core → SQL Server → Confirmation →
Controller → Redirection → View → Utilisateur
```

## 4.2 Points Clés

1. **Séparation des responsabilités** : Chaque couche a un rôle précis
2. **Flux unidirectionnel** : Les données circulent de manière prévisible
3. **Validation à plusieurs niveaux** : Client, serveur, base de données
4. **Traçabilité** : Audit des opérations avec userId et dates
5. **Automatisation** : Services en arrière-plan, calculs automatiques

---

**FIN DU DOCUMENT**
