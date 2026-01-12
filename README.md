# 🏨 Ghotel - Système de Gestion Hôtelière

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-green)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.0-purple)
![License](https://img.shields.io/badge/License-MIT-yellow)

## 📋 Description

**Ghotel** est une application web complète de gestion hôtelière développée avec ASP.NET Core MVC. Elle permet de gérer efficacement toutes les opérations d'un hôtel : réservations, chambres, clients, facturation, paiements et notifications.

## ✨ Fonctionnalités Principales

### 🏨 Gestion des Chambres
- CRUD complet (Créer, Lire, Modifier, Supprimer)
- 5 états : Disponible, Réservée, Occupée, Nettoyage, Maintenance
- Signalement de problèmes de maintenance
- Export PDF/Excel

### 📅 Gestion des Réservations
- Création avec vérification automatique des disponibilités
- Calcul automatique du montant total
- Check-in / Check-out
- États : Confirmée, En cours, Complétée, Annulée
- Mise à jour automatique des réservations expirées
- Export PDF/Excel

### 👥 Gestion des Clients
- Profils clients complets
- Historique des réservations
- CRUD complet
- Export PDF/Excel

### 💰 Gestion de la Facturation
- Génération automatique de factures
- Suivi des paiements (Total, Payé, Restant)
- 4 méthodes de paiement : Carte bancaire, Virement, Espèces, Chèque
- Historique des paiements par réservation
- Export PDF/Excel

### 🔔 Système de Notifications
- Notifications automatiques pour la maintenance
- Alertes pour les chambres nécessitant un nettoyage
- Gestion : Marquer comme lu, Résoudre, Supprimer

### 👤 Gestion des Utilisateurs
- 3 rôles : Administrateur, Réceptionniste, Personnel Entretien
- Authentification sécurisée avec ASP.NET Identity
- CRUD complet des utilisateurs

### 📊 Tableaux de Bord
- Statistiques en temps réel
- Graphiques d'évolution des revenus
- Réservations par mois
- Statistiques de facturation

## 🎭 Acteurs du Système

### 👨‍💼 Gestionnaire (Administrateur)
- Accès complet au système
- Gestion des utilisateurs
- Supervision de toutes les opérations
- Accès aux statistiques et rapports
- Résolution des problèmes de maintenance

### 👩‍💼 Réceptionniste
- Gestion des réservations (création, modification, check-in/check-out)
- Gestion des clients
- Génération et gestion des factures
- Enregistrement des paiements
- Consultation de l'état des chambres

### 🔧 Personnel d'Entretien
- Signalement des problèmes de maintenance
- Modification de l'état des chambres
- Consultation des notifications
- Mise à jour du statut des chambres

## 🛠️ Technologies Utilisées

### Backend
- **ASP.NET Core 8.0** - Framework web
- **Entity Framework Core** - ORM
- **ASP.NET Identity** - Authentification et autorisation
- **SQL Server** - Base de données

### Frontend
- **HTML5 / CSS3** - Structure et style
- **Bootstrap 5** - Framework CSS responsive
- **JavaScript / jQuery** - Interactivité
- **Chart.js** - Graphiques et statistiques

### Outils
- **Visual Studio 2022** - IDE
- **PlantUML** - Diagrammes UML
- **Git** - Contrôle de version

## 📦 Installation

### Prérequis
- .NET 8.0 SDK ou supérieur
- SQL Server 2019 ou supérieur (ou SQL Server Express)
- Visual Studio 2022 (recommandé) ou VS Code

### Étapes d'Installation

1. **Cloner le repository**
```bash
git clone https://github.com/votre-username/ghotel.git
cd ghotel
```

2. **Configurer la base de données**

Modifier `appsettings.json` avec votre chaîne de connexion :
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=GhotelDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

3. **Appliquer les migrations**
```bash
dotnet ef database update
```

4. **Lancer l'application**
```bash
dotnet run
```

5. **Accéder à l'application**
```
https://localhost:5001
```

## 👤 Comptes par Défaut

Après l'initialisation de la base de données, utilisez ces comptes :

### Administrateur
- **Email:** admin@ghotel.com
- **Mot de passe:** Admin@123

### Réceptionniste
- **Email:** receptionniste@ghotel.com
- **Mot de passe:** Recep@123

### Personnel Entretien
- **Email:** entretien@ghotel.com
- **Mot de passe:** Maint@123

## 📁 Structure du Projet

```
Ghotel/
├── Controllers/           # Contrôleurs MVC
│   ├── AccountController.cs
│   ├── ChambresController.cs
│   ├── ClientsController.cs
│   ├── DashboardController.cs
│   ├── FacturationController.cs
│   ├── NotificationsController.cs
│   ├── PaiementsController.cs
│   ├── ReservationsController.cs
│   └── UsersController.cs
├── Models/               # Modèles de données
│   ├── ApplicationUser.cs
│   ├── Chambre.cs
│   ├── Client.cs
│   ├── Facture.cs
│   ├── Notification.cs
│   ├── Paiement.cs
│   └── Reservation.cs
├── Views/                # Vues Razor
├── ViewModels/           # ViewModels
├── Services/             # Services métier
│   ├── ExportService.cs
│   ├── HotelAssistantService.cs
│   └── ReservationAutoUpdateService.cs
├── Data/                 # DbContext et initialisation
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── Migrations/           # Migrations EF Core
├── wwwroot/              # Fichiers statiques
│   ├── css/
│   ├── js/
│   └── image/
└── Documentation/        # Documentation et diagrammes UML
```

## 📊 Diagrammes UML

Le projet inclut plusieurs diagrammes UML dans le dossier `Documentation/` :

- **Diagramme de Cas d'Utilisation** : 36 cas d'utilisation
- **Diagramme de Classes** : 8 entités principales
- **Diagrammes de Séquence** : 3 scénarios principaux

## 🔒 Sécurité

- **Authentification** : ASP.NET Identity avec hachage des mots de passe
- **Autorisation** : Contrôle d'accès basé sur les rôles
- **Protection CSRF** : Anti-forgery tokens sur tous les formulaires
- **Validation** : Validation côté client et serveur
- **Audit** : Traçabilité complète des opérations

## 🚀 Fonctionnalités Avancées

### Automatisation
- Service en arrière-plan pour mettre à jour les réservations expirées
- Génération automatique de factures lors des réservations
- Calcul automatique des montants

### Validation
- Vérification des chevauchements de réservations
- Validation des données côté client et serveur
- Messages d'erreur clairs

### Export
- Export PDF avec mise en page professionnelle
- Export Excel/CSV pour analyse
- Disponible pour : Chambres, Clients, Réservations, Factures

## 📈 Statistiques du Projet

- **Lignes de code** : 5000+
- **Contrôleurs** : 12
- **Modèles** : 8
- **Vues** : 50+
- **Services** : 3
- **Migrations** : 3
- **Cas d'utilisation** : 36

## 🔄 Workflow de Développement

1. **Analyse** : Identification des besoins métier
2. **Conception** : Diagrammes UML (cas d'utilisation, classes, séquence)
3. **Développement** : Implémentation avec ASP.NET Core MVC
4. **Tests** : Tests manuels et validation
5. **Documentation** : README, guides, diagrammes

## 🌟 Points Forts

### Techniques
- Architecture propre (MVC)
- Code maintenable et extensible
- Performant avec EF Core
- Sécurisé avec ASP.NET Identity

### Fonctionnels
- Complet et intuitif
- Automatisé
- Traçable
- Rapports et exports

## 🔮 Perspectives d'Évolution

- 📱 Application mobile pour le personnel
- 🌐 Portail de réservation en ligne pour les clients
- 📧 Notifications Email/SMS
- 💳 Intégration de paiement en ligne
- 📊 Business Intelligence avancée
- 🔗 API REST pour intégrations tierces
- 🌍 Support multi-langue
- ☁️ Déploiement Cloud (Azure/AWS)

## 📝 License

Ce projet est sous licence MIT. Voir le fichier `LICENSE` pour plus de détails.

## 👨‍💻 Auteur

**Votre Nom**
- Email : votre.email@example.com
- GitHub : [@votre-username](https://github.com/votre-username)
- LinkedIn : [Votre Profil](https://linkedin.com/in/votre-profil)

## 🙏 Remerciements

- ASP.NET Core Team pour le framework
- Bootstrap Team pour le framework CSS
- PlantUML pour les diagrammes UML
- Tous les contributeurs open source

## 📞 Support

Pour toute question ou problème :
- Ouvrir une issue sur GitHub
- Envoyer un email à votre.email@example.com

---

**Développé avec ❤️ en utilisant ASP.NET Core**
