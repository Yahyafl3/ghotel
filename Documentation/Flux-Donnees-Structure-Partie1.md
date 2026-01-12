# FLUX DE DONNÉES ET STRUCTURE DU PROJET GHOTEL

**Projet:** Ghotel - Système de Gestion Hôtelière  
**Framework:** ASP.NET Core MVC 8.0  
**Date:** Janvier 2025

---

# TABLE DES MATIÈRES

1. Vue d'ensemble du flux de données
2. Structure détaillée des dossiers
3. Flux de données par fonctionnalité
4. Diagrammes de flux

---

# 1. VUE D'ENSEMBLE DU FLUX DE DONNÉES

## 1.1 Architecture Générale

```
┌─────────────────────────────────────────────────────────────┐
│                    UTILISATEUR (Navigateur)                  │
│                    HTTP Request / Response                   │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    COUCHE PRÉSENTATION                       │
│                         (Views/)                             │
│  - Razor Pages (.cshtml)                                     │
│  - HTML, CSS, JavaScript                                     │
│  - Affichage des données                                     │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    COUCHE CONTRÔLEUR                         │
│                      (Controllers/)                          │
│  - Réception des requêtes HTTP                               │
│  - Validation des données                                    │
│  - Logique métier                                            │
│  - Sélection de la vue                                       │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    COUCHE SERVICES                           │
│                      (Services/)                             │
│  - Logique métier réutilisable                               │
│  - Services transversaux                                     │
│  - Traitement des données                                    │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    COUCHE MODÈLE                             │
│                      (Models/)                               │
│  - Entités métier                                            │
│  - Règles de validation                                      │
│  - Relations entre entités                                   │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    COUCHE ACCÈS DONNÉES                      │
│                        (Data/)                               │
│  - ApplicationDbContext                                      │
│  - Entity Framework Core                                     │
│  - Migrations                                                │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    BASE DE DONNÉES                           │
│                      SQL Server                              │
│  - Tables                                                    │
│  - Relations                                                 │
│  - Contraintes                                               │
└─────────────────────────────────────────────────────────────┘
```

## 1.2 Flux de Données Simplifié

**Requête (Request) :**
```
Utilisateur → View → Controller → Service → Model → Data → Database
```

**Réponse (Response) :**
```
Database → Data → Model → Service → Controller → View → Utilisateur
```

---

# 2. STRUCTURE DÉTAILLÉE DES DOSSIERS

## 2.1 Dossier ROOT (Racine du Projet)

```
Ghotel/
├── Program.cs              # Point d'entrée de l'application
├── appsettings.json        # Configuration de l'application
├── Ghotel.csproj          # Fichier de projet .NET
└── Ghotel.sln             # Solution Visual Studio
```

### Program.cs
**Rôle :** Configuration et démarrage de l'application

**Flux de données :**
1. Configuration des services (DbContext, Identity, MVC)
2. Configuration du pipeline HTTP
3. Initialisation de la base de données
4. Démarrage de l'application

**Code clé :**
```csharp
// Configuration de la base de données
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Configuration d'Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Ajout du service de mise à jour automatique
builder.Services.AddHostedService<ReservationAutoUpdateService>();
```

### appsettings.json
**Rôle :** Configuration de l'application

**Contenu :**
- Chaîne de connexion à la base de données
- Niveaux de logging
- Paramètres de l'application

---

## 2.2 Dossier Controllers/

**Rôle :** Gestion des requêtes HTTP et orchestration de la logique métier

**Nombre de fichiers :** 13 contrôleurs

**Flux de données :**
```
HTTP Request → Routage → Controller Action → 
    ↓
Validation → Traitement → Accès aux données (via DbContext) →
    ↓
Sélection de la vue → Transmission des données → View
```

### Liste des Contrôleurs

#### AccountController.cs
**Responsabilité :** Authentification et gestion de session

**Actions principales :**
- `Login(GET)` : Affiche le formulaire de connexion
- `Login(POST)` : Traite la connexion
- `Logout(POST)` : Déconnexion

**Flux de données :**
```
1. Utilisateur saisit email/password
2. POST vers AccountController.Login()
3. Vérification avec SignInManager
4. Si valide : Récupération des rôles
5. Redirection selon le rôle
```

#### UsersController.cs
**Responsabilité :** Gestion des utilisateurs (CRUD)

**Actions principales :**
- `Index()` : Liste des utilisateurs avec leurs rôles
- `Create()` : Créer un utilisateur
- `Edit()` : Modifier un utilisateur
- `Delete()` : Supprimer un utilisateur

**Flux de données :**
```
1. Admin accède à /Users/Index
2. Controller récupère tous les utilisateurs
3. Pour chaque utilisateur, récupère ses rôles
4. Crée une liste de UserWithRolesViewModel
5. Transmet à la vue
```

#### ChambresController.cs
**Responsabilité :** Gestion des chambres

**Actions principales :**
- `Index()` : Liste des chambres
- `Create()` : Ajouter une chambre
- `Edit()` : Modifier une chambre
- `Delete()` : Supprimer une chambre
- `ReportProblem()` : Signaler un problème

**Flux de données :**
```
1. Utilisateur accède à /Chambres/Index
2. Controller : _context.Chambres.ToListAsync()
3. Récupération de toutes les chambres
4. Transmission à la vue
5. Vue affiche les chambres dans un tableau
```

#### ClientsController.cs
**Responsabilité :** Gestion des clients

**Actions principales :**
- `Index()` : Liste des clients
- `Create()` : Ajouter un client
- `Edit()` : Modifier un client
- `Delete()` : Supprimer un client

**Flux de données :**
```
1. Réceptionniste crée un client
2. POST vers ClientsController.Create()
3. Validation du ModelState
4. _context.Clients.Add(client)
5. _context.SaveChangesAsync()
6. Redirection vers Index
```

#### ReservationsController.cs
**Responsabilité :** Gestion des réservations

**Actions principales :**
- `Index()` : Liste des réservations
- `Create()` : Créer une réservation
- `Edit()` : Modifier une réservation
- `Delete()` : Annuler une réservation
- `CheckIn()` : Enregistrer l'arrivée
- `CheckOut()` : Enregistrer le départ

**Flux de données détaillé (Création) :**
```
1. GET /Reservations/Create
   → Récupère liste des clients
   → Récupère liste des chambres
   → Transmet à la vue

2. Utilisateur remplit le formulaire
   → Sélectionne client
   → Sélectionne chambre
   → Choisit dates

3. POST /Reservations/Create
   → Validation du ModelState
   → Vérification des chevauchements
   → Calcul du montant total
   → Création de la réservation
   → Création automatique de la facture
   → Mise à jour de l'état de la chambre
   → SaveChangesAsync()
   → Redirection vers Index
```
