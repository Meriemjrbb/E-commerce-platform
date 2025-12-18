using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    // Modèle représentant un utilisateur (Client ou Admin)
    [Table("Utilisateur")]
    public class Utilisateur
    {
        // Clé primaire associée à la colonne "IdUtilisateur"
        [Key]
        [Column("IdUtilisateur")]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nom { get; set; }

        [Required, MaxLength(150)]
        public string Email { get; set; }

        // Mot de passe stocké en base (colonne "MotDePasse")
        [Required, MaxLength(255)]
        [Column("MotDePasse")]
        public string Password { get; set; }

        public string Adresse { get; set; }
        public string Telephone { get; set; }

        // Rôle par défaut est "Client", peut être "Admin"
        [Required]
        public string Role { get; set; } = "Client";

        // Un utilisateur possède un unique panier
        public Panier Panier { get; set; }
        
        // Un utilisateur peut avoir passé plusieurs commandes
        public List<Commande> Commandes { get; set; }
    }
}

