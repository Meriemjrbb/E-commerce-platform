using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    [Table("LigneCommande")]
    public class LigneCommande
    {
        [Key]
        [Column("IdLigneCommande")]
        public int Id { get; set; }

        [Column("IdCommande")]
        public int CommandeId { get; set; }

        public Commande Commande { get; set; }

        [Column("IdProduit")]
        public int ProduitId { get; set; }

        public Produit Produit { get; set; }

        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }
    }
}
