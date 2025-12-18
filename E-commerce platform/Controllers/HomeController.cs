using System.Diagnostics;
using E_commerce_platform.Models;
using E_commerce_platform.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_commerce_platform.Controllers
{
    // Le contrôleur principal de l'application (Page d'accueil)
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        // Injection de dépendances : On récupère le Logger pour les logs et le DbContext pour la base de données
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Action de la page d'accueil
        public IActionResult Index()
        {
            // Récupère les 8 derniers produits ajoutés pour les afficher en "Vedette"
            // On inclut (.Include) la catégorie pour afficher son nom sur les cartes produits
            var produits = _context.Produits
                .Include(p => p.Categorie)
                .OrderByDescending(p => p.Id) // Trie par ID du plus récent au plus ancien
                .Take(8) // Limite le résultat à 8 produits
                .ToList();

            return View(produits); // Envoie la liste des produits à la vue Index.cshtml
        }

        // Action pour la page de politique de confidentialité
        public IActionResult Privacy()
        {
            return View();
        }

        // Action pour afficher les erreurs techniques
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Renvoie une vue d'erreur avec l'ID de la requête pour le débogage
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

}
