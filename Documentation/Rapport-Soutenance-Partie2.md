# 3. ARCHITECTURE DU PROJET

## 3.1 Type d'Architecture

Le projet Ghotel utilise le pattern **MVC (Model-View-Controller)**, une architecture en couches qui sépare les responsabilités :

```
┌─────────────────────────────────────────────────────┐
│                   UTILISATEUR                        │
│              (Navigateur Web)                        │
└──────────────────┬──────────────────────────────────┘
                   │ HTTP Request
                   ▼
┌─────────────────────────────────────────────────────┐
│                  CONTROLLER                          │
│  (Gestion des requêtes et logique métier)           │
│  - AccountController                                 │
│  - ReservationsController                            │
│  - ChambresController, etc.                          │
└──────────┬────────────────────────┬─────────────────┘
           │                        │
           │ Manipule               │ Retourne
           ▼                        ▼
┌──────────────────┐      ┌──────────────────┐
│      MODEL       │      │       VIEW       │
│  (Données)       │      │  (Interface)     │
│  - Client        │      │  - Index.cshtml  │
│  - Chambre       │      │  - Create.cshtml │
│  - Reservation   │      │  - Edit.cshtml   │
└────────┬─────────┘      └──────────────────┘
         │
         │ Entity Framework Core
         ▼
┌─────────────────────────────────────────────────────┐
│              BASE DE DONNÉES                         │
│              (SQL Server)                            │
└─────────────────────────────────────────────────────┘
```

## 3.2 Rôle de Chaque Couche

### 3.2.1 Models (Modèles)
**Rôle :** Représentation des données et de la logique métier

**Responsabilités :**
- Définir la structure des entités (Client, Chambre, Reservation, etc.)
- Contenir les règles de validation
- Définir les relations entre les entités
- Mapper avec les tables de la base de données

**Exemple :** La classe `Reservation` contient les propriétés (DateArrivee, DateDepart, MontantTotal) et les méthodes métier (CalculerMontant(), EstExpiree())

### 3.2.2 Views (Vues)
**Rôle :** Interface utilisateur et présentation des données

**Responsabilités :**
- Afficher les données reçues du contrôleur
- Présenter les formulaires de saisie
- Gérer l'interaction utilisateur (boutons, liens)
- Appliquer le design et le style (CSS)

**Exemple :** `Reservations/Index.cshtml` affiche la liste des réservations dans un tableau HTML

### 3.2.3 Controllers (Contrôleurs)
**Rôle :** Orchestration et logique applicative

**Responsabilités :**
- Recevoir les requêtes HTTP de l'utilisateur
- Interagir avec les modèles pour récupérer/modifier les données
- Appliquer la logique métier
- Sélectionner la vue appropriée et lui transmettre les données
- Gérer l'authentification et les autorisations

**Exemple :** `ReservationsController` gère les actions Create, Edit, Delete, CheckIn, CheckOut

### 3.2.4 Data (Couche d'accès aux données)
**Rôle :** Communication avec la base de données

**Composants :**
- **ApplicationDbContext** : Contexte Entity Framework qui représente la session avec la base de données
- **DbInitializer** : Initialisation de la base de données avec des données de test
- **Migrations** : Historique des modifications du schéma de base de données

### 3.2.5 Services (Couche de services)
**Rôle :** Logique métier réutilisable et services transversaux

**Services implémentés :**
- **ReservationAutoUpdateService** : Service en arrière-plan qui met à jour automatiquement l'état des réservations expirées
- **ExportService** : Service pour générer des exports PDF et Excel

### 3.2.6 ViewModels
**Rôle :** Objets de transfert de données entre contrôleurs et vues

**Utilité :**
- Combiner plusieurs modèles pour une vue
- Ajouter des propriétés spécifiques à l'affichage
- Séparer la logique de présentation de la logique métier

**Exemples :**
- `DashboardViewModel` : Agrège les statistiques pour le tableau de bord
- `LoginViewModel` : Contient les champs nécessaires pour la connexion
- `UserWithRolesViewModel` : Combine un utilisateur avec ses rôles

## 3.3 Flux de Traitement d'une Requête

Prenons l'exemple de la création d'une réservation :

1. **Utilisateur** : Le réceptionniste clique sur "Créer une réservation"
2. **Routage** : ASP.NET Core route la requête vers `ReservationsController.Create()` (GET)
3. **Contrôleur** : Prépare les données (liste des clients, liste des chambres disponibles)
4. **Vue** : Affiche le formulaire de création avec les listes déroulantes
5. **Utilisateur** : Remplit le formulaire et clique sur "Enregistrer"
6. **Routage** : La requête POST est envoyée vers `ReservationsController.Create(Reservation)` (POST)
7. **Contrôleur** : 
   - Valide les données
   - Vérifie les disponibilités (pas de chevauchement)
   - Calcule le montant total
   - Enregistre la réservation dans la base de données
   - Crée automatiquement une facture
   - Met à jour l'état de la chambre
8. **Redirection** : Redirige vers la liste des réservations
9. **Vue** : Affiche la liste avec un message de succès

## 3.4 Avantages de cette Architecture

✅ **Séparation des responsabilités** : Chaque couche a un rôle bien défini
✅ **Maintenabilité** : Modifications faciles sans impacter les autres couches
✅ **Testabilité** : Possibilité de tester chaque couche indépendamment
✅ **Réutilisabilité** : Les services et modèles peuvent être réutilisés
✅ **Scalabilité** : Facile d'ajouter de nouvelles fonctionnalités
✅ **Collaboration** : Plusieurs développeurs peuvent travailler en parallèle

---

# 4. STRUCTURE DU PROJET

## 4.1 Arborescence Complète

```
Ghotel/
├── Controllers/           # Contrôleurs MVC (13 fichiers)
├── Models/               # Entités métier (11 fichiers)
├── Views/                # Vues Razor (50+ fichiers)
├── ViewModels/           # Objets de transfert (4 fichiers)
├── Data/                 # Contexte et initialisation (2 fichiers)
├── Services/             # Services métier (2 fichiers)
├── Migrations/           # Migrations EF Core (7 fichiers)
├── wwwroot/              # Ressources statiques
│   ├── css/              # Feuilles de style
│   ├── js/               # Scripts JavaScript
│   ├── lib/              # Bibliothèques (Bootstrap, jQuery)
│   └── image/            # Images et logos
├── Properties/           # Configuration de lancement
├── Documentation/        # Diagrammes UML et documentation
├── Scripts/              # Scripts PowerShell
├── Program.cs            # Point d'entrée de l'application
├── appsettings.json      # Configuration de l'application
└── Ghotel.csproj         # Fichier de projet .NET

```

## 4.2 Description Détaillée des Dossiers

### 4.2.1 Controllers/ (13 contrôleurs)

**Rôle :** Gestion des requêtes HTTP et orchestration de la logique métier

**Fichiers principaux :**
- `AccountController.cs` : Authentification (login, logout)
- `UsersController.cs` : Gestion des utilisateurs (CRUD, attribution de rôles)
- `ChambresController.cs` : Gestion des chambres
- `ClientsController.cs` : Gestion des clients
- `ReservationsController.cs` : Gestion des réservations (création, check-in, check-out)
- `FacturationController.cs` : Gestion des factures
- `PaiementsController.cs` : Enregistrement des paiements
- `NotificationsController.cs` : Gestion des notifications
- `DashboardController.cs` : Tableau de bord administrateur
- `ReceptionistDashboardController.cs` : Tableau de bord réceptionniste
- `MaintenanceDashboardController.cs` : Tableau de bord personnel entretien
- `HomeController.cs` : Page d'accueil
- `ContactController.cs` : Page de contact

**Attributs importants :**
- `[Authorize]` : Nécessite une authentification
- `[Authorize(Roles = "Admin")]` : Nécessite un rôle spécifique
- `[HttpPost]` : Méthode appelée lors d'une soumission de formulaire
- `[ValidateAntiForgeryToken]` : Protection contre les attaques CSRF

### 4.2.2 Models/ (11 entités)

**Rôle :** Définition des entités métier et de leurs relations

**Entités principales :**
1. `ApplicationUser.cs` : Utilisateur du système (hérite de IdentityUser)
2. `Client.cs` : Client de l'hôtel
3. `Chambre.cs` : Chambre de l'hôtel
4. `Reservation.cs` : Réservation d'une chambre
5. `Facture.cs` : Facture associée à une réservation
6. `Paiement.cs` : Paiement effectué pour une réservation
7. `Notification.cs` : Notification système

**Énumérations :**
8. `EtatChambre.cs` : Disponible, Reservee, Occupee, Nettoyage, Maintenance
9. `EtatReservation.cs` : Confirmee, EnCours, Completee, Annulee, EnAttente
10. `MethodePaiement.cs` : CarteBancaire, Virement, Especes, Cheque

**Autres :**
11. `ErrorViewModel.cs` : Modèle pour les pages d'erreur
