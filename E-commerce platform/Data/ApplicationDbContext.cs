using E_commerce_platform.Models;
using Microsoft.EntityFrameworkCore;

namespace E_commerce_platform.Data
{
    // Le contexte est la classe centrale qui permet de communiquer avec la base de données via Entity Framework
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Chaque DbSet représente une table dans la base SQL
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Panier> Paniers { get; set; }
        public DbSet<LignePanier> LignesPanier { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }

        // Configuration avancée des relations entre les tables
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation 1-à-1 : Un utilisateur a un seul panier, et un panier appartient à un seul utilisateur
            modelBuilder.Entity<Panier>()
                .HasOne(p => p.Utilisateur)
                .WithOne(u => u.Panier)
                .HasForeignKey<Panier>(p => p.UtilisateurId);
        }
    }
}

