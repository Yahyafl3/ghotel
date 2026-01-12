# RAPPORT DE SOUTENANCE - PROJET GHOTEL
## Système de Gestion Hôtelière

**Étudiant:** FALHAOUI Yahya  
**Encadrante:** Mme. Sabri Aziza  
**Année Universitaire:** 2024-2025

---

# 1. PRÉSENTATION GÉNÉRALE

## 1.1 Objectif du Projet

Ghotel est un système de gestion hôtelière complet développé avec ASP.NET Core MVC pour automatiser et optimiser l'ensemble des opérations d'un établissement hôtelier : gestion des chambres, réservations, clients, facturation et personnel.

## 1.2 Problématique Résolue

**Problèmes identifiés :**
- Gestion manuelle des réservations (erreurs, doubles réservations)
- Suivi difficile de l'état des chambres
- Facturation complexe et calculs manuels
- Communication inefficace entre services
- Absence de statistiques et rapports

**Solutions apportées :**
- Système centralisé accessible par tous les services
- Automatisation des processus (calculs, vérifications, notifications)
- Traçabilité complète des opérations
- Tableaux de bord et statistiques en temps réel
- Interface intuitive adaptée à chaque rôle

## 1.3 Acteurs du Système

1. **Gestionnaire (Admin)** : Supervision complète, gestion des utilisateurs, statistiques
2. **Réceptionniste** : Réservations, check-in/out, facturation, paiements
3. **Personnel d'Entretien** : Signalement de problèmes, gestion de l'état des chambres

---

# 2. TECHNOLOGIES UTILISÉES

## 2.1 Stack Technique

**Backend :**
- **C# 12.0** avec **.NET 8.0**
- **ASP.NET Core MVC** : Framework web avec pattern MVC
- **Entity Framework Core 8.0** : ORM pour l'accès aux données
- **ASP.NET Identity** : Authentification et gestion des rôles
- **SQL Server** : Base de données relationnelle

**Frontend :**
- **HTML5 / CSS3** : Structure et style
- **JavaScript / jQuery** : Interactivité
- **Bootstrap 5** : Framework CSS responsive
- **Razor Pages** : Moteur de templates

**Bibliothèques :**
- **iTextSharp** : Génération de PDF
- **Chart.js** : Graphiques et statistiques

**Outils :**
- Visual Studio 2022, SQL Server Management Studio, Git, PlantUML

---

# 3. ARCHITECTURE DU PROJET

## 3.1 Pattern MVC

```
Utilisateur (Navigateur)
        ↓
    CONTROLLER (Logique métier)
    ↙         ↘
MODEL          VIEW
(Données)      (Interface)
    ↓
BASE DE DONNÉES
```

**Avantages :**
- Séparation des responsabilités
- Code maintenable et testable
- Réutilisabilité des composants

## 3.2 Structure du Projet

```
Ghotel/
├── Controllers/      # 13 contrôleurs (Account, Users, Chambres, Reservations, etc.)
├── Models/          # 8 entités + 3 énumérations
├── Views/           # 50+ vues Razor
├── ViewModels/      # 4 ViewModels
├── Data/            # DbContext et initialisation
├── Services/        # Services métier (Export, AutoUpdate)
├── Migrations/      # 3 migrations EF Core
└── wwwroot/         # CSS, JS, images
```

---

# 4. MODÈLE DE DONNÉES

## 4.1 Entités Principales

**ApplicationUser** : Utilisateurs du système (Admin, Réceptionniste, Personnel)
- Hérite de IdentityUser
- Propriétés : Prenom, Nom, DateCreation
- Relations : Notifications, ReservationsCreees, PaiementsEnregistres

**Client** : Clients de l'hôtel
- Propriétés : Prenom, Nom, Email, Telephone, Adresse
- Relation : 1 Client → N Reservations

**Chambre** : Chambres de l'hôtel
- Propriétés : Numero, NombreLits, PrixParNuit, Etat, Description
- États : Disponible, Reservee, Occupee, Nettoyage, Maintenance
- Relation : 1 Chambre → N Reservations

**Reservation** : Réservations
- Propriétés : ClientId, ChambreId, DateArrivee, DateDepart, Etat, MontantTotal
- États : Confirmee, EnCours, Completee, Annulee, EnAttente
- Relations : N-1 Client, N-1 Chambre, 1-1 Facture, 1-N Paiements

**Facture** : Factures
- Propriétés : Numero, MontantTotal, MontantPaye, MontantRestant, DateFacture
- Relation : 1-1 Reservation

**Paiement** : Paiements
- Propriétés : Montant, Methode, DatePaiement, Reference
- Méthodes : CarteBancaire, Virement, Especes, Cheque
- Relation : N-1 Reservation

**Notification** : Notifications système
- Propriétés : Titre, Message, Type, Lue, DateCreation
- Types : Maintenance, Info, Probleme

## 4.2 Relations

- Client → Reservations (1-N)
- Chambre → Reservations (1-N)
- Reservation → Facture (1-1)
- Reservation → Paiements (1-N)
- ApplicationUser → Reservations (1-N, audit)
- ApplicationUser → Paiements (1-N, audit)

---

# 5. FONCTIONNALITÉS PRINCIPALES

## 5.1 Authentification et Gestion des Utilisateurs

**Connexion :**
- Authentification avec ASP.NET Identity
- Redirection selon le rôle (Admin, Réceptionniste, Personnel)
- Sécurité : Hachage des mots de passe, protection CSRF

**Gestion des utilisateurs (Admin) :**
- CRUD complet des utilisateurs
- Attribution et modification des rôles
- Consultation de la liste avec rôles affichés

## 5.2 Gestion des Chambres

**Opérations :**
- Créer, modifier, supprimer (Admin)
- Consulter (tous les rôles)
- Changer l'état (Admin, Réceptionniste, Personnel)

**Signalement de problèmes (Personnel) :**
- Signaler un problème sur une chambre
- Création automatique d'une notification pour l'admin
- Changement d'état en "Maintenance"

## 5.3 Gestion des Réservations

**Créer une réservation :**
1. Sélectionner client et chambre
2. Choisir dates d'arrivée et départ
3. Vérification automatique des disponibilités (pas de chevauchement)
4. Calcul automatique du montant (durée × prix)
5. Création de la réservation + facture automatique
6. Changement d'état de la chambre en "Reservee"

**Check-in :**
- Réservation → "EnCours"
- Chambre → "Occupee"

**Check-out :**
- Réservation → "Completee"
- Chambre → "Nettoyage"

**Mise à jour automatique :**
- Service en arrière-plan (toutes les minutes)
- Détecte les réservations expirées
- Met à jour automatiquement les états

## 5.4 Facturation et Paiements

**Génération de factures :**
- Automatique lors de la création d'une réservation
- Numéro unique généré
- Montants : Total, Payé, Restant

**Enregistrement des paiements :**
- Saisir montant et méthode de paiement
- Mise à jour automatique de la facture
- Traçabilité : qui a enregistré le paiement

**Export PDF :**
- Factures professionnelles avec logo
- Détails complets (client, réservation, paiements)
- Génération avec iTextSharp

## 5.5 Système de Notifications

**Création :**
- Signalement de problèmes par le personnel
- Alertes système automatiques

**Gestion (Admin) :**
- Consulter toutes les notifications
- Marquer comme lue
- Résoudre les problèmes de maintenance
- Supprimer les notifications

## 5.6 Tableaux de Bord

**Dashboard Admin :**
- Statistiques : chambres, clients, réservations, revenus
- Graphiques d'évolution (6 derniers mois)
- Listes : réservations récentes, chambres en maintenance, paiements récents

**Dashboard Réceptionniste :**
- Réservations du jour
- Chambres disponibles
- Check-ins et check-outs à effectuer

**Dashboard Personnel :**
- Chambres en nettoyage
- Chambres en maintenance
- Notifications à traiter

---

# 6. SÉCURITÉ

## 6.1 Authentification et Autorisation

**ASP.NET Identity :**
- Hachage sécurisé des mots de passe (PBKDF2)
- Politique de mots de passe : 6 caractères min, majuscule, minuscule, chiffre
- Gestion des sessions et cookies

**Autorisation basée sur les rôles :**
```csharp
[Authorize(Roles = "Admin")]  // Seul l'admin
[Authorize(Roles = "Admin,Receptionniste")]  // Admin ou Réceptionniste
```

## 6.2 Protection Contre les Attaques

**CSRF (Cross-Site Request Forgery) :**
- Tokens anti-forgery sur tous les formulaires
- Validation automatique avec `[ValidateAntiForgeryToken]`

**XSS (Cross-Site Scripting) :**
- Encodage automatique dans Razor
- Validation des entrées utilisateur

**SQL Injection :**
- Entity Framework paramétrise automatiquement les requêtes
- Pas de requêtes SQL brutes

## 6.3 Validation des Données

**Côté serveur :**
- Attributs de validation (`[Required]`, `[EmailAddress]`, `[StringLength]`)
- Vérification dans ModelState

**Côté client :**
- jQuery Validation
- Feedback immédiat à l'utilisateur

**Validation métier :**
- Vérification des chevauchements de réservations
- Validation des montants de paiement
- Contrôle de cohérence des dates

## 6.4 Audit et Traçabilité

**Champs d'audit :**
- `CreeParUserId` : Qui a créé la réservation
- `EnregistreParUserId` : Qui a enregistré le paiement
- `DateCreation` : Quand l'opération a été effectuée

**Historique :**
- Consultation des opérations par utilisateur
- Traçabilité complète de toutes les actions

---

# 7. GESTION DES DONNÉES

## 7.1 Entity Framework Core

**ApplicationDbContext :**
- Hérite de IdentityDbContext
- DbSet pour chaque entité
- Configuration des relations dans OnModelCreating

**Migrations :**
1. InitialCreate : Création des tables
2. AddNotifications : Ajout des notifications
3. AjoutRelationsAudit : Ajout des champs d'audit

**Initialisation :**
- Création automatique des rôles
- Utilisateur admin par défaut (admin@ghotel.com / Admin@123456)
- Données de test (chambres, clients)

## 7.2 Opérations CRUD

**Create :** `_context.Add(entity)` + `SaveChangesAsync()`
**Read :** `_context.Entities.Include().ToListAsync()`
**Update :** `_context.Update(entity)` + `SaveChangesAsync()`
**Delete :** `_context.Remove(entity)` + `SaveChangesAsync()`

**Requêtes LINQ :**
- Filtrage : `Where()`
- Tri : `OrderBy()`, `OrderByDescending()`
- Agrégation : `Count()`, `Sum()`, `Average()`
- Relations : `Include()` (Eager Loading)

---

# 8. DIFFICULTÉS RENCONTRÉES ET SOLUTIONS

## 8.1 Problèmes Techniques

**Chevauchements de réservations :**
- Problème : Empêcher les doubles réservations
- Solution : Requête LINQ complexe vérifiant les chevauchements de dates

**Calcul automatique des montants :**
- Problème : Calculer le montant selon la durée
- Solution : Calcul automatique avec minimum 1 nuit

**Mise à jour automatique :**
- Problème : Mettre à jour les réservations expirées
- Solution : Service en arrière-plan (Hosted Service)

**Génération de PDF :**
- Problème : Créer des factures professionnelles
- Solution : iTextSharp avec mise en forme personnalisée

**Affichage des rôles :**
- Problème : Afficher les rôles dans la liste des utilisateurs
- Solution : ViewModel (UserWithRolesViewModel)

## 8.2 Solutions Adoptées

- Séparation des responsabilités (Services, ViewModels)
- Validation à plusieurs niveaux (client, serveur, métier)
- Gestion des erreurs avec try-catch et messages utilisateur
- Documentation du code et commentaires
- Tests manuels approfondis

---

# 9. AMÉLIORATIONS FUTURES

## 9.1 Fonctionnalités

- **Application mobile** : iOS/Android pour le personnel
- **Portail client** : Réservation en ligne, paiement sécurisé
- **Notifications avancées** : Email, SMS, push
- **Business Intelligence** : Tableaux de bord avancés, prévisions
- **Intégrations** : API REST, Booking.com, systèmes de paiement

## 9.2 Optimisations

- **Performance** : Cache (Redis), pagination, lazy loading
- **Scalabilité** : Déploiement cloud (Azure/AWS), load balancing
- **Sécurité** : Authentification 2FA, audit logs détaillés
- **UX** : Interface moderne (React/Vue), mode sombre, multilingue

---

# 10. CONCLUSION

## 10.1 Résumé

Ghotel est un système de gestion hôtelière complet qui répond aux besoins réels d'un établissement hôtelier. Développé avec ASP.NET Core MVC et Entity Framework Core, il offre une solution moderne, sécurisée et performante.

**Points forts :**
- ✅ Architecture MVC solide et maintenable
- ✅ Fonctionnalités complètes (36 cas d'utilisation)
- ✅ Sécurité robuste (authentification, autorisation, protection)
- ✅ Automatisation (calculs, mises à jour, génération)
- ✅ Traçabilité complète (audit)
- ✅ Interface intuitive et responsive
- ✅ Extensibilité et évolutivité

## 10.2 Compétences Acquises

**Techniques :**
- Développement web avec ASP.NET Core MVC
- Gestion de bases de données avec Entity Framework Core
- Sécurité (ASP.NET Identity, protection contre les attaques)
- Frontend (HTML, CSS, JavaScript, Bootstrap)

**Méthodologiques :**
- Analyse des besoins métier
- Conception UML (cas d'utilisation, classes, séquences)
- Architecture logicielle (MVC, services, séparation des responsabilités)
- Gestion de projet et résolution de problèmes

**Bonnes pratiques :**
- Code propre et documenté
- Validation et gestion des erreurs
- Tests et qualité
- Gestion de version (Git)

## 10.3 Impact

Ce projet démontre la capacité à :
- Analyser un domaine métier complexe
- Concevoir une solution informatique adaptée
- Implémenter des fonctionnalités avancées
- Assurer la sécurité et la qualité
- Créer une interface professionnelle
- Documenter et présenter un projet technique

**Ghotel** constitue une base solide pour un système de gestion hôtelière en production, avec des perspectives d'évolution prometteuses.

---

# ANNEXES

## Statistiques du Projet

- **Code** : 5000+ lignes de C#
- **Contrôleurs** : 13
- **Modèles** : 8 entités + 3 énumérations
- **Vues** : 50+
- **Services** : 3
- **Migrations** : 3
- **Cas d'utilisation** : 36
- **Diagrammes UML** : 5

## Technologies

- .NET 8.0, ASP.NET Core MVC, Entity Framework Core
- SQL Server, ASP.NET Identity
- HTML5, CSS3, JavaScript, Bootstrap 5, jQuery
- iTextSharp, Chart.js
- Visual Studio 2022, Git, PlantUML

---

**Merci pour votre attention !**
