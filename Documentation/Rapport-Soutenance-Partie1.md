# RAPPORT DE SOUTENANCE - PROJET GHOTEL
## Système de Gestion Hôtelière

**Étudiant:** FALHAOUI Yahya  
**Encadrante:** Mme. Sabri Aziza  
**Année Universitaire:** 2024-2025

---

# 1. PRÉSENTATION GÉNÉRALE DU PROJET

## 1.1 Objectif du Projet

Le projet **Ghotel** est un système de gestion hôtelière complet développé pour automatiser et optimiser l'ensemble des opérations d'un établissement hôtelier. L'objectif principal est de fournir une solution informatique centralisée qui permet de gérer efficacement les chambres, les réservations, les clients, la facturation et le personnel.

## 1.2 Problématique Résolue

Les hôtels font face à plusieurs défis opérationnels :
- **Gestion manuelle des réservations** : Risque d'erreurs, de doubles réservations et de perte d'informations
- **Suivi difficile des chambres** : État des chambres (disponible, occupée, maintenance) non centralisé
- **Facturation complexe** : Calculs manuels sujets aux erreurs, suivi des paiements difficile
- **Communication inefficace** : Manque de coordination entre la réception, l'entretien et l'administration
- **Absence de statistiques** : Difficulté à analyser les performances et prendre des décisions

**Ghotel résout ces problèmes en offrant :**
- Un système centralisé accessible par tous les services
- Une automatisation des processus (calculs, vérifications, notifications)
- Une traçabilité complète de toutes les opérations
- Des tableaux de bord et statistiques en temps réel
- Une interface intuitive adaptée à chaque rôle

## 1.3 Public Cible

Le système s'adresse à trois catégories d'utilisateurs :

1. **Gestionnaire (Administrateur)** : Directeur ou gérant de l'hôtel
   - Supervision complète des opérations
   - Gestion du personnel et des utilisateurs
   - Accès aux statistiques et rapports
   - Prise de décisions stratégiques

2. **Réceptionniste** : Personnel de la réception
   - Gestion des réservations et check-in/check-out
   - Enregistrement des paiements
   - Génération des factures
   - Gestion des clients

3. **Personnel d'Entretien** : Équipe de maintenance et nettoyage
   - Signalement des problèmes
   - Mise à jour de l'état des chambres
   - Consultation des notifications

## 1.4 Contexte Académique

Ce projet s'inscrit dans le cadre de la formation en développement d'applications web avec les technologies Microsoft .NET. Il démontre la maîtrise de :
- L'analyse et la conception orientée objet (UML)
- Le développement web avec ASP.NET Core MVC
- La gestion de bases de données avec Entity Framework Core
- L'implémentation de la sécurité et de l'authentification
- Les bonnes pratiques de développement logiciel

---

# 2. TECHNOLOGIES UTILISÉES

## 2.1 Langage de Programmation

**C# 12.0** (.NET 8.0)
- Langage orienté objet moderne et typé
- Support des fonctionnalités avancées (LINQ, async/await, pattern matching)
- Écosystème riche et documentation complète
- Performance optimale pour les applications web

## 2.2 Framework et Bibliothèques

### Framework Principal
**ASP.NET Core 8.0 MVC**
- Framework web open-source et multiplateforme
- Pattern MVC (Model-View-Controller) pour la séparation des responsabilités
- Performance élevée et scalabilité
- Support natif de l'injection de dépendances

### ORM (Object-Relational Mapping)
**Entity Framework Core 8.0**
- Mapping objet-relationnel pour simplifier l'accès aux données
- Migrations automatiques pour la gestion du schéma de base de données
- LINQ pour les requêtes fortement typées
- Support des relations complexes entre entités

### Authentification et Autorisation
**ASP.NET Core Identity**
- Système d'authentification robuste et sécurisé
- Gestion des utilisateurs, rôles et permissions
- Hachage des mots de passe avec algorithmes sécurisés
- Support de l'authentification à deux facteurs (extensible)

### Génération de PDF
**iTextSharp.LGPLv2.Core 3.4.22**
- Bibliothèque pour la génération de documents PDF
- Création de factures et rapports professionnels
- Support des tableaux, images et mise en forme

## 2.3 Base de Données

**Microsoft SQL Server**
- Système de gestion de base de données relationnelle
- Intégrité référentielle et transactions ACID
- Performance optimale pour les applications .NET
- Outils de gestion intégrés (SQL Server Management Studio)

**Structure de la base de données :**
- 8 tables principales (Users, Clients, Chambres, Reservations, Factures, Paiements, Notifications, Roles)
- Relations one-to-many et one-to-one
- Contraintes d'intégrité référentielle
- Index pour optimiser les performances

## 2.4 Frontend

### Technologies Web
- **HTML5** : Structure sémantique des pages
- **CSS3** : Styles et animations modernes
- **JavaScript / jQuery** : Interactivité côté client
- **Bootstrap 5** : Framework CSS responsive
- **Chart.js** : Graphiques et visualisations de données

### Moteur de Templates
**Razor Pages**
- Syntaxe hybride C#/HTML
- Génération dynamique de contenu
- Layouts et composants réutilisables
- Validation côté client et serveur

## 2.5 Outils de Développement

**Visual Studio 2022**
- IDE complet pour le développement .NET
- Débogage avancé
- IntelliSense et refactoring
- Intégration Git

**SQL Server Management Studio (SSMS)**
- Gestion de la base de données
- Exécution de requêtes SQL
- Visualisation des données

**Git / GitHub**
- Contrôle de version
- Collaboration et historique des modifications
- Branches pour les fonctionnalités

**PlantUML**
- Génération de diagrammes UML
- Documentation technique
- Diagrammes de classes, cas d'utilisation, séquences
