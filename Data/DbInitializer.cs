using Ghotel.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ghotel.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Appliquer les migrations
                await context.Database.MigrateAsync();

                // Créer les rôles (toujours, même si la BD existe)
                var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var roles = new[] { "Admin", "Receptionniste", "Client", "PersonnelEntretien" };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                    }
                }

                // Vérifier si les données existent déjà
                if (context.Clients.Any())
                {
                    return; // La base de données a déjà été initialisée
                }

                // Créer un utilisateur administrateur
                var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@ghotel.com",
                    Email = "admin@ghotel.com",
                    Prenom = "Admin",
                    Nom = "Ghotel",
                    EmailConfirmed = true
                };

                if (!await userManager.Users.AnyAsync(u => u.UserName == adminUser.UserName))
                {
                    var result = await userManager.CreateAsync(adminUser, "Admin@123456");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                    }
                }

                // Ajouter des chambres
                var chambres = new[]
                {
                    new Chambre { Numero = "101", NombreLits = 1, PrixParNuit = 50, Etat = EtatChambre.Disponible, Description = "Chambre simple" },
                    new Chambre { Numero = "102", NombreLits = 2, PrixParNuit = 80, Etat = EtatChambre.Disponible, Description = "Chambre double" },
                    new Chambre { Numero = "103", NombreLits = 2, PrixParNuit = 100, Etat = EtatChambre.Disponible, Description = "Chambre deluxe" },
                    new Chambre { Numero = "201", NombreLits = 1, PrixParNuit = 60, Etat = EtatChambre.Disponible, Description = "Chambre simple étage 2" },
                    new Chambre { Numero = "202", NombreLits = 2, PrixParNuit = 90, Etat = EtatChambre.Disponible, Description = "Chambre double étage 2" }
                };

                context.Chambres.AddRange(chambres);

                // Ajouter des clients
                var clients = new[]
                {
                    new Client { Prenom = "Jean", Nom = "Dupont", Email = "jean.dupont@email.com", Telephone = "0123456789", Adresse = "123 Rue de Paris" },
                    new Client { Prenom = "Marie", Nom = "Martin", Email = "marie.martin@email.com", Telephone = "0987654321", Adresse = "456 Avenue de Lyon" },
                    new Client { Prenom = "Pierre", Nom = "Bernard", Email = "pierre.bernard@email.com", Telephone = "0555555555", Adresse = "789 Boulevard de Marseille" }
                };

                context.Clients.AddRange(clients);
                await context.SaveChangesAsync();
            }
        }
    }
}
