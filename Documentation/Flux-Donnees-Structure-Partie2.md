#### FacturationController.cs
**Responsabilité :** Gestion des factures

**Actions principales :**
- `Index()` : Liste des factures
- `Details()` : Détails d'une facture avec paiements
- `Create()` : Créer une facture
- `Edit()` : Modifier une facture

**Flux de données :**
```
1. Accès à /Facturation/Details/5
2. Récupération de la facture avec Include(Reservation.Client)
3. Récupération des paiements liés
4. Transmission à la vue
5. Affichage des détails + historique des paiements
```

#### PaiementsController.cs
**Responsabilité :** Enregistrement des paiements

**Actions principales :**
- `Create()` : Enregistrer un paiement
- `Index()` : Liste des paiements

**Flux de données :**
```
1. Réceptionniste sur page facture
2. Clique "Enregistrer un paiement"
3. POST /Paiements/Create
   → Validation du montant
   → Création du paiement
   → Mise à jour de la facture (MontantPaye, MontantRestant)
   → Enregistrement de l'utilisateur (audit)
   → SaveChangesAsync()
4. Redirection vers détails de la facture
```

#### NotificationsController.cs
**Responsabilité :** Gestion des notifications

**Actions principales :**
- `Index()` : Liste des notifications
- `MarkAsRead()` : Marquer comme lue
- `ResolveMaintenance()` : Résoudre un problème
- `Delete()` : Supprimer une notification

#### DashboardController.cs
**Responsabilité :** Tableau de bord administrateur

**Flux de données :**
```
1. Admin accède à /Dashboard/Index
2. Calcul des statistiques :
   → Count des chambres
   → Count des chambres disponibles
   → Sum des revenus
   → Revenus par mois (6 derniers mois)
   → Réservations récentes
3. Création du DashboardViewModel
4. Transmission à la vue
5. Affichage des graphiques et statistiques
```

---

## 2.3 Dossier Models/

**Rôle :** Définition des entités métier et de leurs relations

**Nombre de fichiers :** 11 fichiers (8 entités + 3 énumérations)

**Flux de données :**
```
Controller → Model (validation) → DbContext → Database
Database → DbContext → Model → Controller → View
```

### Entités et Leur Rôle

#### ApplicationUser.cs
**Type :** Entité utilisateur (hérite de IdentityUser)

**Flux de données :**
```
Création :
1. Admin saisit informations utilisateur
2. UsersController.Create()
3. UserManager.CreateAsync(user, password)
4. Hachage du mot de passe
5. Insertion dans AspNetUsers
6. Attribution du rôle
7. Insertion dans AspNetUserRoles
```

#### Client.cs
**Type :** Entité client

**Relations :**
- 1 Client → N Reservations

**Flux de données :**
```
Utilisation :
1. Création d'une réservation
2. Sélection du client dans une liste déroulante
3. ClientId stocké dans Reservation
4. Lors de l'affichage : Include(r => r.Client)
5. Accès aux propriétés du client (Nom, Email, etc.)
```

#### Chambre.cs
**Type :** Entité chambre

**États possibles :**
- Disponible, Reservee, Occupee, Nettoyage, Maintenance

**Flux de données :**
```
Changement d'état :
1. Création de réservation → Reservee
2. Check-in → Occupee
3. Check-out → Nettoyage
4. Signalement problème → Maintenance
5. Réparation terminée → Disponible
```

#### Reservation.cs
**Type :** Entité réservation (entité centrale)

**Relations :**
- N Reservations → 1 Client
- N Reservations → 1 Chambre
- 1 Reservation → 1 Facture
- 1 Reservation → N Paiements

**Flux de données complet :**
```
Cycle de vie :
1. Création (Etat = Confirmee)
   → Calcul du montant
   → Création de la facture
   → Chambre.Etat = Reservee

2. Check-in (Etat = EnCours)
   → Chambre.Etat = Occupee

3. Check-out (Etat = Completee)
   → Chambre.Etat = Nettoyage

4. Annulation (Etat = Annulee)
   → Chambre.Etat = Disponible
```

#### Facture.cs
**Type :** Entité facture

**Flux de données :**
```
Génération automatique :
1. Création de réservation
2. Calcul du montant total
3. Création de la facture :
   → Numero = "FAC-" + Ticks
   → MontantTotal = Reservation.MontantTotal
   → MontantPaye = 0
   → MontantRestant = MontantTotal
4. Insertion dans la base
```

#### Paiement.cs
**Type :** Entité paiement

**Flux de données :**
```
Enregistrement :
1. Réceptionniste saisit montant et méthode
2. Création du paiement
3. Mise à jour de la facture :
   → MontantPaye += paiement.Montant
   → MontantRestant -= paiement.Montant
4. Enregistrement de l'utilisateur (audit)
5. SaveChangesAsync()
```

#### Notification.cs
**Type :** Entité notification

**Flux de données :**
```
Création :
1. Personnel signale un problème
2. Création de la notification :
   → Titre = "Problème - Chambre X"
   → Message = Description
   → Type = "Maintenance"
   → ChambreId = X
   → Lue = false
3. Insertion dans la base
4. Admin voit la notification dans son dashboard
```

---

## 2.4 Dossier Views/

**Rôle :** Interface utilisateur (présentation des données)

**Nombre de fichiers :** 50+ fichiers .cshtml

**Flux de données :**
```
Controller → View (avec Model) → Razor Engine → HTML → Navigateur
```

### Structure des Vues

```
Views/
├── Account/           # Authentification
│   ├── Login.cshtml
│   └── Register.cshtml
├── Chambres/          # Gestion des chambres
│   ├── Index.cshtml
│   ├── Create.cshtml
│   ├── Edit.cshtml
│   ├── Details.cshtml
│   └── Delete.cshtml
├── Clients/           # Gestion des clients
├── Reservations/      # Gestion des réservations
├── Facturation/       # Gestion des factures
├── Users/             # Gestion des utilisateurs
├── Dashboard/         # Tableaux de bord
├── Shared/            # Composants partagés
│   ├── _Layout.cshtml
│   ├── _LoginPartial.cshtml
│   └── Error.cshtml
├── _ViewImports.cshtml
└── _ViewStart.cshtml
```

### Flux de Données dans une Vue

**Exemple : Chambres/Index.cshtml**

```
1. Controller prépare les données :
   var chambres = await _context.Chambres.ToListAsync();
   return View(chambres);

2. Vue reçoit le modèle :
   @model IEnumerable<Chambre>

3. Razor génère le HTML :
   @foreach (var chambre in Model)
   {
       <tr>
           <td>@chambre.Numero</td>
           <td>@chambre.PrixParNuit</td>
           <td>@chambre.Etat</td>
       </tr>
   }

4. HTML envoyé au navigateur

5. Navigateur affiche le tableau
```

### Composants Partagés

#### _Layout.cshtml
**Rôle :** Template principal de l'application

**Contenu :**
- En-tête avec navigation
- Menu adapté selon le rôle
- Zone de contenu (@RenderBody())
- Scripts JavaScript

**Flux de données :**
```
1. Chaque vue utilise ce layout
2. @RenderBody() remplacé par le contenu de la vue
3. Menu affiché selon User.IsInRole()
4. Génération du HTML final
```

---

## 2.5 Dossier ViewModels/

**Rôle :** Objets de transfert de données entre contrôleurs et vues

**Nombre de fichiers :** 4 fichiers

**Flux de données :**
```
Controller → Création du ViewModel → Transmission à la vue
Vue → Affichage des données du ViewModel
```

### ViewModels et Leur Utilisation

#### DashboardViewModel.cs
**Rôle :** Agréger les statistiques pour le tableau de bord

**Flux de données :**
```
1. DashboardController.Index()
2. Calcul de toutes les statistiques
3. Création du ViewModel :
   var model = new DashboardViewModel
   {
       TotalChambres = count1,
       ChambresDisponibles = count2,
       RevenuTotal = sum1,
       ReservationsRecentes = list1,
       // ...
   };
4. return View(model);
5. Vue affiche toutes les statistiques
```

#### LoginViewModel.cs
**Rôle :** Données de connexion

**Flux de données :**
```
1. GET /Account/Login
   → Affiche formulaire vide

2. Utilisateur saisit email/password

3. POST /Account/Login
   → Validation du ViewModel
   → Tentative de connexion
   → Si succès : redirection
   → Si échec : retour au formulaire avec erreurs
```

#### UserWithRolesViewModel.cs
**Rôle :** Combiner utilisateur et ses rôles

**Flux de données :**
```
1. UsersController.Index()
2. Pour chaque utilisateur :
   var roles = await _userManager.GetRolesAsync(user);
   usersWithRoles.Add(new UserWithRolesViewModel
   {
       User = user,
       Roles = roles
   });
3. Transmission de la liste à la vue
4. Vue affiche utilisateur + rôles
```

---

## 2.6 Dossier Data/

**Rôle :** Couche d'accès aux données

**Nombre de fichiers :** 2 fichiers

**Flux de données :**
```
Controller → DbContext → Entity Framework → SQL Server
SQL Server → Entity Framework → DbContext → Controller
```

### ApplicationDbContext.cs
**Rôle :** Contexte Entity Framework (session avec la base de données)

**Flux de données :**
```
1. Injection dans le contrôleur :
   public ReservationsController(ApplicationDbContext context)
   {
       _context = context;
   }

2. Utilisation dans les actions :
   var reservations = await _context.Reservations
       .Include(r => r.Client)
       .Include(r => r.Chambre)
       .ToListAsync();

3. Entity Framework :
   → Génère la requête SQL
   → Exécute sur SQL Server
   → Mappe les résultats vers les objets C#
   → Retourne les entités

4. Contrôleur utilise les entités
```

**Configuration des relations :**
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Relation Reservation → Client
    modelBuilder.Entity<Reservation>()
        .HasOne(r => r.Client)
        .WithMany(c => c.Reservations)
        .HasForeignKey(r => r.ClientId)
        .OnDelete(DeleteBehavior.Cascade);
    
    // Configuration des précisions décimales
    modelBuilder.Entity<Chambre>()
        .Property(c => c.PrixParNuit)
        .HasPrecision(10, 2);
}
```

### DbInitializer.cs
**Rôle :** Initialisation de la base de données

**Flux de données :**
```
1. Démarrage de l'application (Program.cs)
2. DbInitializer.InitializeAsync()
3. Vérification si données existent
4. Si non :
   → Création des rôles
   → Création de l'admin
   → Ajout de chambres de test
   → Ajout de clients de test
5. SaveChangesAsync()
```
