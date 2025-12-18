using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    [Table("Panier")]
    public class Panier
    {
        [Key]
        [Column("IdPanier")]
        public int Id { get; set; }

        [Column("IdUtilisateur")]
        public int UtilisateurId { get; set; }

        public Utilisateur Utilisateur { get; set; }

        public List<LignePanier> Lignes { get; set; }
    }
}
