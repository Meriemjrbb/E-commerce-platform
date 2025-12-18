using Microsoft.AspNetCore.Mvc;
using E_commerce_platform.Data;
using E_commerce_platform.Models;

namespace E_commerce_platform.Controllers
{
    // Ce contrôleur gère la gestion (CRUD) des catégories de produits. 
    // Il est principalement utilisé par l'administrateur pour organiser la boutique.
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Injection du contexte de base de données
        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Affiche la liste complète des catégories disponibles
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // Affiche les détails d'une catégorie spécifique (via son ID)
        public IActionResult Details(int id)
        {
            var categorie = _context.Categories.Find(id);
            if (categorie == null) return NotFound();
            return View(categorie);
        }

        // Affiche le formulaire de création d'une nouvelle catégorie
        public IActionResult Create()
        {
            return View();
        }

        // Action POST pour enregistrer la nouvelle catégorie en base de données
        [HttpPost]
        [ValidateAntiForgeryToken] // Sécurité contre les attaques CSRF
        public IActionResult Create(Categorie categorie)
        {
            // On retire "Produits" de la validation car c'est une relation (navigation property)
            // et elle est nulle lors de la création initiale.
            ModelState.Remove("Produits");
            
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Veuillez corriger les erreurs ci-dessous.";
                return View(categorie);
            }

            _context.Categories.Add(categorie);
            _context.SaveChanges();

            TempData["Success"] = "Catégorie créée avec succès !";
            return RedirectToAction("Index");
        }

        // Affiche le formulaire de modification pour une catégorie existante
        public IActionResult Edit(int id)
        {
            var categorie = _context.Categories.Find(id);
            if (categorie == null) return NotFound();
            return View(categorie);
        }

        // Action POST pour enregistrer les modifications d'une catégorie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Categorie categorie)
        {
            if (id != categorie.Id) return NotFound();
            
            ModelState.Remove("Produits");
            
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Veuillez corriger les erreurs ci-dessous.";
                return View(categorie);
            }

            _context.Categories.Update(categorie);
            _context.SaveChanges();

            TempData["Success"] = "Catégorie modifiée avec succès !";
            return RedirectToAction("Index");
        }

        // Affiche la page de confirmation de suppression
        public IActionResult Delete(int id)
        {
            var categorie = _context.Categories.Find(id);
            if (categorie == null) return NotFound();

            return View(categorie);
        }

        // Action POST finale pour supprimer réellement la catégorie de la base
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var categorie = _context.Categories.Find(id);

            if (categorie != null)
            {
                _context.Categories.Remove(categorie);
                _context.SaveChanges();
                TempData["Success"] = "Catégorie supprimée.";
            }

            return RedirectToAction("Index");
        }
    }

}