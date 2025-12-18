using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_commerce_platform.Data;
using E_commerce_platform.Models;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace E_commerce_platform.Controllers
{
    public class CommandesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommandesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTE DES COMMANDES (pour l'utilisateur connecté ou admin)
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            IQueryable<Commande> query = _context.Commandes
                .Include(c => c.Utilisateur);

            // Si c'est un client, afficher seulement ses commandes
            if (userRole != "Admin" && userId.HasValue)
            {
                query = query.Where(c => c.UtilisateurId == userId.Value);
            }

            var commandes = query.OrderByDescending(c => c.DateCommande).ToList();
            return View(commandes);
        }

        // DETAILS D'UNE COMMANDE
        public IActionResult Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            var commande = _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefault(c => c.Id == id);

            if (commande == null)
                return NotFound();

            // Vérifier que l'utilisateur peut voir cette commande
            if (userRole != "Admin" && commande.UtilisateurId != userId)
            {
                TempData["Error"] = "Vous n'avez pas accès à cette commande.";
                return RedirectToAction("Index");
            }

            return View(commande);
        }

        // CHECKOUT - Page de validation de commande
        public IActionResult Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Veuillez vous connecter pour passer une commande.";
                return RedirectToAction("Login", "Account");
            }

            var panier = _context.Paniers
                .Include(p => p.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefault(p => p.UtilisateurId == userId);

            if (panier == null || panier.Lignes == null || !panier.Lignes.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index", "Cart");
            }

            // Vérifier le stock
            foreach (var ligne in panier.Lignes)
            {
                if (ligne.Produit.Stock < ligne.Quantite)
                {
                    TempData["Error"] = $"Stock insuffisant pour {ligne.Produit.Nom}. Il ne reste que {ligne.Produit.Stock} article(s).";
                    return RedirectToAction("Index", "Cart");
                }
            }

            var utilisateur = _context.Utilisateurs.Find(userId);
            var model = new CheckoutViewModel
            {
                Nom = utilisateur.Nom,
                Email = utilisateur.Email,
                Adresse = utilisateur.Adresse,
                Telephone = utilisateur.Telephone
            };

            ViewBag.Panier = panier;
            ViewBag.Total = panier.Lignes.Sum(l => l.Produit.Prix * l.Quantite);

            return View(model);
        }

        // TRAITEMENT DE LA COMMANDE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                var panier = _context.Paniers
                    .Include(p => p.Lignes)
                        .ThenInclude(l => l.Produit)
                    .FirstOrDefault(p => p.UtilisateurId == userId);

                ViewBag.Panier = panier;
                ViewBag.Total = panier?.Lignes?.Sum(l => l.Produit.Prix * l.Quantite) ?? 0;
                return View(model);
            }

            var panierCommande = _context.Paniers
                .Include(p => p.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefault(p => p.UtilisateurId == userId);

            if (panierCommande == null || panierCommande.Lignes == null || !panierCommande.Lignes.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index", "Cart");
            }

            // Vérifier le stock une dernière fois
            foreach (var ligne in panierCommande.Lignes)
            {
                if (ligne.Produit.Stock < ligne.Quantite)
                {
                    TempData["Error"] = $"Stock insuffisant pour {ligne.Produit.Nom}.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            // Calculer le total
            decimal montantTotal = panierCommande.Lignes.Sum(l => l.Produit.Prix * l.Quantite);

            // Créer la commande
            var commande = new Commande
            {
                UtilisateurId = userId.Value,
                DateCommande = DateTime.Now,
                MontantTotal = montantTotal,
                Statut = "En attente"
            };

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();

            // Créer les lignes de commande et mettre à jour le stock
            foreach (var lignePanier in panierCommande.Lignes)
            {
                var ligneCommande = new LigneCommande
                {
                    CommandeId = commande.Id,
                    ProduitId = lignePanier.ProduitId,
                    Quantite = lignePanier.Quantite,
                    PrixUnitaire = lignePanier.Produit.Prix
                };
                _context.LignesCommande.Add(ligneCommande);

                // Réduire le stock
                lignePanier.Produit.Stock -= lignePanier.Quantite;
            }

            // Vider le panier
            _context.LignesPanier.RemoveRange(panierCommande.Lignes);
            await _context.SaveChangesAsync();

            // Mettre à jour les informations utilisateur si modifiées
            var utilisateur = _context.Utilisateurs.Find(userId);
            if (utilisateur != null)
            {
                utilisateur.Adresse = model.Adresse;
                utilisateur.Telephone = model.Telephone;
                _context.Update(utilisateur);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Confirmation", new { id = commande.Id });
        }

        // CONFIRMATION DE COMMANDE
        public IActionResult Confirmation(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            var commande = _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefault(c => c.Id == id);

            if (commande == null)
                return NotFound();

            // Vérifier que l'utilisateur peut voir cette commande
            if (userRole != "Admin" && commande.UtilisateurId != userId)
            {
                TempData["Error"] = "Vous n'avez pas accès à cette commande.";
                return RedirectToAction("Index");
            }

            return View(commande);
        }

        // FORMULAIRE CREATE
        public IActionResult Create()
        {
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Email");
            return View();
        }

        // AJOUT D'UNE COMMANDE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Commande commande)
        {
            if (!ModelState.IsValid)
            {
                ViewData["UtilisateurId"] =
                    new SelectList(_context.Utilisateurs, "Id", "Email", commande.UtilisateurId);

                return View(commande);
            }

            _context.Commandes.Add(commande);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // FORMULAIRE EDIT
        public IActionResult Edit(int id)
        {
            var commande = _context.Commandes.Find(id);

            if (commande == null)
                return NotFound();

            ViewData["UtilisateurId"] =
                new SelectList(_context.Utilisateurs, "Id", "Email", commande.UtilisateurId);

            return View(commande);
        }

        // MODIFICATION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Commande commande)
        {
            if (id != commande.Id)
                return NotFound();

            // Exclure les propriétés de navigation de la validation
            ModelState.Remove("Utilisateur");
            ModelState.Remove("Lignes");

            if (!ModelState.IsValid)
            {
                ViewData["UtilisateurId"] =
                    new SelectList(_context.Utilisateurs, "Id", "Email", commande.UtilisateurId);
                TempData["Error"] = "Veuillez corriger les erreurs ci-dessous.";
                return View(commande);
            }

            _context.Commandes.Update(commande);
            _context.SaveChanges();

            TempData["Success"] = "Statut de la commande modifié avec succès !";
            return RedirectToAction("Index");
        }

        // CONFIRMATION DELETE
        public IActionResult Delete(int id)
        {
            var commande = _context.Commandes
                .Include(c => c.Utilisateur)
                .FirstOrDefault(c => c.Id == id);

            if (commande == null)
                return NotFound();

            return View(commande);
        }

        // SUPPRESSION DÉFINITIVE
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var commande = _context.Commandes.Find(id);

            if (commande != null)
            {
                _context.Commandes.Remove(commande);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }

    // ViewModel pour le checkout
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom complet")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "L'adresse est requise")]
        [Display(Name = "Adresse de livraison")]
        public string Adresse { get; set; }

        [Required(ErrorMessage = "Le téléphone est requis")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; }
    }
}
