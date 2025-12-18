using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    // Indique que cette classe est liée à la table "Produit" dans la base de données
    [Table("Produit")]
    public class Produit
    {
        // Clé primaire de la table, associée à la colonne "IdProduit"
        [Key]
        [Column("IdProduit")]
        public int Id { get; set; }

        // Le nom est obligatoire
        [Required]
        public string Nom { get; set; }

        public string Description { get; set; }
        public decimal Prix { get; set; }
        public int Stock { get; set; }

        // URL de l'image du produit pour l'affichage web
        public string ImageUrl { get; set; }

        // Clé étrangère vers la catégorie
        [Column("IdCategorie")]
        public int CategorieId { get; set; }

        // Propriété de navigation : permet d'accéder à l'objet Categorie lié
        public Categorie Categorie { get; set; }
    }
}

