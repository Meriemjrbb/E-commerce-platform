using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_commerce_platform.Data;
using E_commerce_platform.Models;

namespace E_commerce_platform.Controllers
{
    // Contrôleur gérant toutes les opérations liées au panier d'achat
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Le constructeur reçoit le contexte de base de données par injection de dépendances
        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action pour afficher le contenu du panier de l'utilisateur
        public IActionResult Index()
        {
            // Récupération de l'ID de l'utilisateur stocké en Session lors de la connexion
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Veuillez vous connecter pour accéder à votre panier.";
                return RedirectToAction("Login", "Account");
            }

            // Récupère le panier de l'utilisateur en incluant les détails des produits et des catégories liés
            var panier = _context.Paniers
                .Include(p => p.Lignes) // Inclut les lignes du panier
                    .ThenInclude(l => l.Produit) // Pour chaque ligne, inclut le produit
                        .ThenInclude(pr => pr.Categorie) // Pour chaque produit, inclut sa catégorie
                .FirstOrDefault(p => p.UtilisateurId == userId);

            // Si l'utilisateur n'a pas encore de panier en base, on en crée un
            if (panier == null)
            {
                panier = new Panier { UtilisateurId = userId.Value };
                _context.Paniers.Add(panier);
                _context.SaveChanges();
            }

            // Calcul du montant total du panier (Somme des Prix * Quantités)
            decimal total = 0;
            if (panier.Lignes != null)
            {
                total = panier.Lignes.Sum(l => l.Produit.Prix * l.Quantite);
            }

            ViewBag.Total = total; // On passe le total à la vue via le ViewBag
            return View(panier); // On envoie le modèle 'panier' à la vue Index.cshtml
        }

        // Action déclenchée par le bouton "Ajouter au panier"
        [HttpPost]
        public IActionResult AddToCart(int produitId, int quantite = 1)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Veuillez vous connecter pour ajouter des produits au panier.";
                return RedirectToAction("Login", "Account");
            }

            // On cherche le produit en base
            var produit = _context.Produits.Find(produitId);
            if (produit == null)
            {
                TempData["Error"] = "Produit introuvable.";
                return RedirectToAction("Index", "Produits");
            }

            // Vérification si le stock est suffisant
            if (produit.Stock < quantite)
            {
                TempData["Error"] = $"Stock insuffisant. Il ne reste que {produit.Stock} article(s).";
                return RedirectToAction("Details", "Produits", new { id = produitId });
            }

            // Récupération du panier de l'utilisateur
            var panier = _context.Paniers
                .Include(p => p.Lignes)
                .FirstOrDefault(p => p.UtilisateurId == userId);

            if (panier == null)
            {
                panier = new Panier { UtilisateurId = userId.Value };
                _context.Paniers.Add(panier);
                _context.SaveChanges();
            }

            // Vérifie si le produit est déjà présent dans le panier pour simplement augmenter la quantité
            var ligneExistante = panier.Lignes?.FirstOrDefault(l => l.ProduitId == produitId);

            if (ligneExistante != null)
            {
                // Mise à jour de la quantité si le stock le permet
                if (ligneExistante.Quantite + quantite > produit.Stock)
                {
                    TempData["Error"] = $"Stock insuffisant. Vous avez déjà {ligneExistante.Quantite} article(s) dans votre panier.";
                    return RedirectToAction("Details", "Produits", new { id = produitId });
                }
                ligneExistante.Quantite += quantite;
            }
            else
            {
                // Sinon on crée une nouvelle ligne dans le panier
                var nouvelleLigne = new LignePanier
                {
                    PanierId = panier.Id,
                    ProduitId = produitId,
                    Quantite = quantite
                };
                _context.LignesPanier.Add(nouvelleLigne);
            }

            _context.SaveChanges(); // Enregistre les modifications en base de données
            TempData["Success"] = $"{produit.Nom} ajouté au panier !";
            return RedirectToAction("Details", "Produits", new { id = produitId });
        }

        // Modifier la quantité d'un article - Version avec rechargement de page
        [HttpPost]
        public IActionResult UpdateQuantity(int ligneId, int quantite)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Veuillez vous connecter.";
                return RedirectToAction("Login", "Account");
            }

            var ligne = _context.LignesPanier
                .Include(l => l.Produit)
                .Include(l => l.Panier)
                .FirstOrDefault(l => l.Id == ligneId && l.Panier.UtilisateurId == userId);

            if (ligne == null)
            {
                TempData["Error"] = "Article introuvable.";
                return RedirectToAction("Index");
            }

            if (quantite <= 0)
            {
                // Si la quantité est 0 ou moins, on considère qu'il veut supprimer l'article
                return RemoveItem(ligneId);
            }

            if (quantite > ligne.Produit.Stock)
            {
                TempData["Error"] = $"Stock insuffisant. Il ne reste que {ligne.Produit.Stock} article(s).";
                return RedirectToAction("Index");
            }

            ligne.Quantite = quantite;
            _context.SaveChanges();

            TempData["Success"] = "Quantité mise à jour.";
            return RedirectToAction("Index");
        }

        // Supprimer un article du panier - Version avec rechargement de page
        [HttpPost]
        public IActionResult RemoveItem(int ligneId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ligne = _context.LignesPanier
                .Include(l => l.Panier)
                .FirstOrDefault(l => l.Id == ligneId && l.Panier.UtilisateurId == userId);

            if (ligne != null)
            {
                _context.LignesPanier.Remove(ligne);
                _context.SaveChanges();
                TempData["Success"] = "Article retiré du panier.";
            }

            return RedirectToAction("Index");
        }

        // Action pour vider tout le panier d'un coup
        [HttpPost]
        public IActionResult ClearCart()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Veuillez vous connecter.";
                return RedirectToAction("Login", "Account");
            }

            var panier = _context.Paniers
                .Include(p => p.Lignes)
                .FirstOrDefault(p => p.UtilisateurId == userId);

            if (panier != null && panier.Lignes != null)
            {
                _context.LignesPanier.RemoveRange(panier.Lignes);
                _context.SaveChanges();
            }

            TempData["Success"] = "Panier vidé avec succès.";
            return RedirectToAction("Index");
        }
    }
}




