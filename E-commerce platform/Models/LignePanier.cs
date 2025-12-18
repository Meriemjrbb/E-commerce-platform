using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    [Table("LignePanier")]
    public class LignePanier
    {
        [Key]
        [Column("IdLignePanier")]
        public int Id { get; set; }

        [Column("IdPanier")]
        public int PanierId { get; set; }

        public Panier Panier { get; set; }

        [Column("IdProduit")]
        public int ProduitId { get; set; }

        public Produit Produit { get; set; }

        public int Quantite { get; set; }
    }
}
