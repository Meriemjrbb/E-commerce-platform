using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce_platform.Models
{
    [Table("Commande")]
    public class Commande
    {
        [Key]
        [Column("IdCommande")]
        public int Id { get; set; }

        [Column("IdUtilisateur")]
        public int UtilisateurId { get; set; }

        //Objet contenant les infos du client
        public Utilisateur Utilisateur { get; set; }

        public DateTime DateCommande { get; set; }
        public decimal MontantTotal { get; set; }
        public string Statut { get; set; }

        public List<LigneCommande> Lignes { get; set; }
    }
}
