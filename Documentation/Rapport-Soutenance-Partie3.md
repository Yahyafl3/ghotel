# 5. DESCRIPTION DES CLASSES PRINCIPALES

## 5.1 Classe ApplicationUser

**Fichier :** `Models/ApplicationUser.cs`

**Rôle :** Représente un utilisateur du système (Admin, Réceptionniste, Personnel Entretien)

**Héritage :** Hérite de `IdentityUser` (ASP.NET Core Identity)

**Attributs principaux :**
```csharp
public class ApplicationUser : IdentityUser
{
    public string? Prenom { get; set; }              // Prénom de l'utilisateur
    public string? Nom { get; set; }                 // Nom de l'utilisateur
    public DateTime DateCreation { get; set; }       // Date de création du compte
    
    // Relations inverses pour l'audit
    public ICollection<Notification>? Notifications { get; set; }
    public ICollection<Reservation>? ReservationsCreees { get; set; }
    public ICollection<Paiement>? PaiementsEnregistres { get; set; }
}
```

**Propriétés héritées de IdentityUser :**
- `Id` : Identifiant unique (GUID)
- `UserName` : Nom d'utilisateur (email)
- `Email` : Adresse email
- `PasswordHash` : Mot de passe haché
- `PhoneNumber` : Numéro de téléphone

**Relations :**
- Un utilisateur peut créer plusieurs réservations (1-N)
- Un utilisateur peut enregistrer plusieurs paiements (1-N)
- Un utilisateur peut recevoir plusieurs notifications (1-N)

**Utilisation :**
- Authentification et autorisation
- Traçabilité des opérations (qui a fait quoi)
- Gestion des rôles (Admin, Réceptionniste, PersonnelEntretien)

---

## 5.2 Classe Client

**Fichier :** `Models/Client.cs`

**Rôle :** Représente un client de l'hôtel

**Attributs principaux :**
```csharp
public class Client
{
    public int Id { get; set; }                      // Identifiant unique
    public string? Prenom { get; set; }              // Prénom du client
    public string? Nom { get; set; }                 // Nom du client
    public string? Email { get; set; }               // Email du client
    public string? Telephone { get; set; }           // Téléphone du client
    public string? Adresse { get; set; }             // Adresse du client
    public DateTime DateCreation { get; set; }       // Date d'ajout dans le système
    
    // Relation inverse
    public ICollection<Reservation>? Reservations { get; set; }
}
```

**Méthodes clés :**
- Pas de méthodes métier complexes (entité simple)
- Les opérations CRUD sont gérées par le contrôleur

**Relations :**
- Un client peut avoir plusieurs réservations (1-N)

**Utilisation :**
- Stockage des informations clients
- Historique des réservations par client
- Génération de factures avec les coordonnées du client

---

## 5.3 Classe Chambre

**Fichier :** `Models/Chambre.cs`

**Rôle :** Représente une chambre de l'hôtel

**Attributs principaux :**
```csharp
public class Chambre
{
    public int Id { get; set; }                      // Identifiant unique
    public string? Numero { get; set; }              // Numéro de la chambre (ex: "101")
    public int NombreLits { get; set; }              // Nombre de lits
    public decimal PrixParNuit { get; set; }         // Prix par nuit
    public EtatChambre Etat { get; set; }            // État actuel
    public string? Description { get; set; }         // Description de la chambre
    public DateTime DateCreation { get; set; }       // Date d'ajout
    
    // Relation inverse
    public ICollection<Reservation>? Reservations { get; set; }
}
```

**Énumération EtatChambre :**
```csharp
public enum EtatChambre
{
    Disponible,    // Chambre libre et prête
    Reservee,      // Chambre réservée mais pas encore occupée
    Occupee,       // Chambre actuellement occupée
    Nettoyage,     // Chambre en cours de nettoyage
    Maintenance    // Chambre en maintenance
}
```

**Méthodes métier (potentielles) :**
- `EstDisponible()` : Vérifie si la chambre est disponible
- `ChangerEtat(EtatChambre nouvelEtat)` : Change l'état de la chambre

**Relations :**
- Une chambre peut avoir plusieurs réservations (1-N)
- Une chambre peut avoir plusieurs notifications (1-N)

**Utilisation :**
- Gestion de l'inventaire des chambres
- Vérification des disponibilités
- Calcul des revenus
- Suivi de la maintenance

---

## 5.4 Classe Reservation

**Fichier :** `Models/Reservation.cs`

**Rôle :** Représente une réservation de chambre par un client

**Attributs principaux :**
```csharp
public class Reservation
{
    public int Id { get; set; }                      // Identifiant unique
    public int ClientId { get; set; }                // Clé étrangère vers Client
    public int ChambreId { get; set; }               // Clé étrangère vers Chambre
    public DateTime DateArrivee { get; set; }        // Date d'arrivée prévue
    public DateTime DateDepart { get; set; }         // Date de départ prévue
    public EtatReservation Etat { get; set; }        // État de la réservation
    public decimal MontantTotal { get; set; }        // Montant total calculé
    public DateTime DateCreation { get; set; }       // Date de création
    public string? CreeParUserId { get; set; }       // Qui a créé la réservation
    
    // Relations de navigation
    public Client? Client { get; set; }
    public Chambre? Chambre { get; set; }
    public Facture? Facture { get; set; }
    public ICollection<Paiement>? Paiements { get; set; }
}
```

**Énumération EtatReservation :**
```csharp
public enum EtatReservation
{
    Confirmee,     // Réservation confirmée
    EnCours,       // Client actuellement dans la chambre
    Completee,     // Séjour terminé
    Annulee,       // Réservation annulée
    EnAttente      // En attente de confirmation
}
```

**Méthodes métier :**
```csharp
public decimal CalculerMontant()
{
    var duree = (DateDepart - DateArrivee).Days;
    if (duree == 0) duree = 1;
    return duree * Chambre.PrixParNuit;
}

public int CalculerDuree()
{
    return (DateDepart - DateArrivee).Days;
}

public bool EstExpiree()
{
    return DateTime.Now > DateDepart && Etat == EtatReservation.Confirmee;
}
```

**Relations :**
- Une réservation appartient à un client (N-1)
- Une réservation appartient à une chambre (N-1)
- Une réservation a une facture (1-1)
- Une réservation peut avoir plusieurs paiements (1-N)
- Une réservation est créée par un utilisateur (N-1)

**Utilisation :**
- Gestion du cycle de vie d'une réservation
- Vérification des disponibilités
- Calcul automatique des montants
- Génération de factures

---

## 5.5 Classe Facture

**Fichier :** `Models/Facture.cs`

**Rôle :** Représente une facture associée à une réservation

**Attributs principaux :**
```csharp
public class Facture
{
    public int Id { get; set; }                      // Identifiant unique
    public int ReservationId { get; set; }           // Clé étrangère vers Reservation
    public string? Numero { get; set; }              // Numéro de facture unique
    public decimal MontantTotal { get; set; }        // Montant total de la facture
    public decimal MontantPaye { get; set; }         // Montant déjà payé
    public decimal MontantRestant { get; set; }      // Montant restant à payer
    public DateTime DateFacture { get; set; }        // Date de génération
    public DateTime? DateEcheance { get; set; }      // Date limite de paiement
    
    // Relation de navigation
    public Reservation? Reservation { get; set; }
}
```

**Méthodes métier :**
```csharp
public decimal CalculerMontantRestant()
{
    return MontantTotal - MontantPaye;
}

public void MarquerPayee()
{
    MontantPaye = MontantTotal;
    MontantRestant = 0;
}

public string GenererNumero()
{
    return "FAC-" + DateTime.Now.Ticks;
}

public byte[] GenererPDF()
{
    // Utilise ExportService pour générer le PDF
}
```

**Relations :**
- Une facture appartient à une réservation (1-1)

**Utilisation :**
- Suivi des paiements
- Génération de documents PDF
- Calcul des montants restants
- Historique financier

---

## 5.6 Classe Paiement

**Fichier :** `Models/Paiement.cs`

**Rôle :** Représente un paiement effectué pour une réservation

**Attributs principaux :**
```csharp
public class Paiement
{
    public int Id { get; set; }                      // Identifiant unique
    public int ReservationId { get; set; }           // Clé étrangère vers Reservation
    public decimal Montant { get; set; }             // Montant du paiement
    public MethodePaiement Methode { get; set; }     // Méthode de paiement
    public DateTime DatePaiement { get; set; }       // Date du paiement
    public string? Reference { get; set; }           // Référence du paiement
    public string? EnregistreParUserId { get; set; } // Qui a enregistré le paiement
    
    // Relation de navigation
    public Reservation? Reservation { get; set; }
}
```

**Énumération MethodePaiement :**
```csharp
public enum MethodePaiement
{
    CarteBancaire,  // Paiement par carte
    Virement,       // Virement bancaire
    Especes,        // Paiement en espèces
    Cheque          // Paiement par chèque
}
```

**Méthodes métier :**
```csharp
public bool Valider()
{
    return Montant > 0 && !string.IsNullOrEmpty(Reference);
}

public string GenererReference()
{
    return "PAY-" + DateTime.Now.Ticks;
}
```

**Relations :**
- Un paiement appartient à une réservation (N-1)
- Un paiement est enregistré par un utilisateur (N-1)

**Utilisation :**
- Enregistrement des paiements partiels ou complets
- Suivi de la méthode de paiement
- Traçabilité (qui a enregistré le paiement)
- Mise à jour automatique de la facture

---

## 5.7 Classe Notification

**Fichier :** `Models/Notification.cs`

**Rôle :** Représente une notification système (maintenance, alertes)

**Attributs principaux :**
```csharp
public class Notification
{
    public int Id { get; set; }                      // Identifiant unique
    public string? Titre { get; set; }               // Titre de la notification
    public string? Message { get; set; }             // Message détaillé
    public string? Type { get; set; }                // Type (Maintenance, Info, Probleme)
    public int? ChambreId { get; set; }              // Chambre concernée (optionnel)
    public int? ReservationId { get; set; }          // Réservation concernée (optionnel)
    public string? UserId { get; set; }              // Utilisateur destinataire
    public bool Lue { get; set; }                    // Notification lue ou non
    public DateTime DateCreation { get; set; }       // Date de création
    
    // Relations de navigation
    public Chambre? Chambre { get; set; }
    public Reservation? Reservation { get; set; }
}
```

**Méthodes métier :**
```csharp
public void MarquerCommeLue()
{
    Lue = true;
}

public void Envoyer()
{
    // Logique d'envoi (email, SMS, etc.)
}
```

**Relations :**
- Une notification peut concerner une chambre (N-1)
- Une notification peut concerner une réservation (N-1)
- Une notification est destinée à un utilisateur (N-1)

**Utilisation :**
- Communication entre services (réception ↔ entretien)
- Alertes de maintenance
- Notifications de problèmes
- Suivi des tâches
