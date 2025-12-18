using System.Diagnostics;
using System.Net;
using E_commerce_platform.Data;
using E_commerce_platform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace E_commerce_platform.Controllers
{
    // Ce contrôleur gère tout ce qui concerne les produits : l'affichage, la recherche, et l'administration (CRUD).
    public class ProduitsController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Injection du contexte de base de données pour interagir avec SQL Server
        public ProduitsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // ACTION : LISTE DES PRODUITS (Catalogue)
        // Gère : Recherche, Filtre par catégorie, Tri et Pagination
        // ===============================
        public IActionResult Index(string searchTerm, int? categorieId, string sortBy = "nom", int page = 1, int pageSize = 12)
        {
            // Initialisation des valeurs par défaut pour éviter les erreurs
            if (string.IsNullOrEmpty(sortBy)) sortBy = "nom";
            if (page < 1) page = 1;

            // On commence par inclure l'objet Categorie pour chaque produit (Jointure SQL)
            var query = _context.Produits.Include(p => p.Categorie).AsQueryable();

            // 1. FILTRE PAR RECHERCHE : On cherche dans le nom ou la description
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.Nom.Contains(searchTerm) || 
                                         (p.Description != null && p.Description.Contains(searchTerm)));
            }

            // 2. FILTRE PAR CATÉGORIE : Si une catégorie est sélectionnée
            if (categorieId.HasValue && categorieId.Value > 0)
            {
                query = query.Where(p => p.CategorieId == categorieId.Value);
            }

            // 3. TRI (ORDER BY) : Selon le choix de l'utilisateur
            switch (sortBy.ToLower())
            {
                case "prix-asc":
                    query = query.OrderBy(p => p.Prix);
                    break;
                case "prix-desc":
                    query = query.OrderByDescending(p => p.Prix);
                    break;
                case "nom":
                default:
                    query = query.OrderBy(p => p.Nom);
                    break;
            }

            // 4. PAGINATION
            // On compte le nombre total d'articles après filtres
            int totalItems = 0;
            try { totalItems = query.Count(); } catch { totalItems = 0; }
            
            // Calcul du nombre de pages totales
            var totalPages = totalItems > 0 ? (int)Math.Ceiling(totalItems / (double)pageSize) : 0;
            
            // On récupère uniquement les produits de la page actuelle (Skip : sauter, Take : prendre)
            var produits = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // On renvoie toutes les infos à la vue via le ViewBag pour maintenir l'état des filtres
            ViewBag.SearchTerm = searchTerm;
            ViewBag.CategorieId = categorieId;
            ViewBag.SortBy = sortBy;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.PageSize = pageSize;
            ViewBag.Categories = _context.Categories.ToList();

            return View(produits);
        }

        // ===============================
        // ACTION : DÉTAILS D'UN PRODUIT
        // ===============================
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            // Récupère le produit avec sa catégorie liée
            var produit = _context.Produits
                                  .Include(p => p.Categorie)
                                  .FirstOrDefault(p => p.Id == id);

            if (produit == null) return NotFound();

            return View(produit);
        }

        // ===============================
        // ACTION : FORMULAIRE D'AJOUT (GET)
        // ===============================
        public IActionResult Create()
        {
            // Prépare la liste des catégories pour la liste déroulante (id stocké, nom affiché)
            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom");
            return View();
        }

        // ===============================
        // ACTION : TRAITEMENT DE L'AJOUT (POST)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Produit produit)
        {
            // On ignore la validation de l'objet Categorie car il sera rempli par la base de données
            ModelState.Remove("Categorie");
            
            if (ModelState.IsValid)
            {
                _context.Add(produit);
                _context.SaveChanges();
                TempData["Success"] = "Produit créé avec succès !";
                return RedirectToAction(nameof(Index));
            }

            // Si erreur, on réaffiche le formulaire avec les données déjà saisies
            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom", produit.CategorieId);
            TempData["Error"] = "Veuillez corriger les erreurs.";
            return View(produit);
        }

        // ===============================
        // ACTION : FORMULAIRE DE MODIFICATION (GET)
        // ===============================
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var produit = _context.Produits.Find(id);
            if (produit == null) return NotFound();

            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom", produit.CategorieId);
            return View(produit);
        }

        // ===============================
        // ACTION : TRAITEMENT DE LA MODIFICATION (POST)
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Produit produit)
        {
            if (id != produit.Id) return NotFound();

            ModelState.Remove("Categorie");

            if (ModelState.IsValid)
            {
                _context.Update(produit);
                _context.SaveChanges();
                TempData["Success"] = "Produit mis à jour !";
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategorieId"] = new SelectList(_context.Categories, "Id", "Nom", produit.CategorieId);
            return View(produit);
        }

        // ===============================
        // ACTION : CONFIRMATION SUPPRESSION (GET)
        // ===============================
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var produit = _context.Produits
                                  .Include(p => p.Categorie)
                                  .FirstOrDefault(p => p.Id == id);

            if (produit == null) return NotFound();

            return View(produit);
        }

        // ===============================
        // ACTION : SUPPRESSION DÉFINITIVE (POST)
        // ===============================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var produit = _context.Produits.Find(id);

            if (produit != null)
            {
                _context.Produits.Remove(produit);
                _context.SaveChanges();
                TempData["Success"] = "Produit supprimé.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

}
