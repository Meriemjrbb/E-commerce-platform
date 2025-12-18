using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    //Ça dit à Entity Framework que cette classe correspond à la table SQL "Categorie".
    [Table("Categorie")]
    public class Categorie
    {
        [Key]
        [Column("IdCategorie")]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        public List<Produit> Produits { get; set; }
    }
}
