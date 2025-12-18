using System.Linq;
using E_commerce_platform.Data;
using E_commerce_platform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_commerce_platform.Controllers
{
    public class LigneCommandesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LigneCommandesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTE
        public IActionResult Index()
        {
            var lignes = _context.LignesCommande
                        .Include(l => l.Commande)
                        .Include(l => l.Produit)
                        .ToList();

            return View(lignes);
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var ligne = _context.LignesCommande
                                .Include(l => l.Commande)
                                .Include(l => l.Produit)
                                .FirstOrDefault(l => l.Id == id);

            if (ligne == null)
                return NotFound();

            return View(ligne);
        }

        // FORMULAIRE AJOUT
        public IActionResult Create()
        {
            ViewBag.Commandes = _context.Commandes.ToList();
            ViewBag.Produits = _context.Produits.ToList();

            return View();
        }

        // AJOUT
        [HttpPost]
        public IActionResult Create(LigneCommande ligne)
        {
            _context.LignesCommande.Add(ligne);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // FORMULAIRE MODIFICATION
        public IActionResult Edit(int id)
        {
            var ligne = _context.LignesCommande.Find(id);

            if (ligne == null)
                return NotFound();

            ViewBag.Commandes = _context.Commandes.ToList();
            ViewBag.Produits = _context.Produits.ToList();

            return View(ligne);
        }

        // MODIFICATION
        [HttpPost]
        public IActionResult Edit(LigneCommande ligne)
        {
            _context.LignesCommande.Update(ligne);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // CONFIRMATION SUPPRESSION
        public IActionResult Delete(int id)
        {
            var ligne = _context.LignesCommande
                                .Include(l => l.Commande)
                                .Include(l => l.Produit)
                                .FirstOrDefault(l => l.Id == id);

            if (ligne == null)
                return NotFound();

            return View(ligne);
        }

        // SUPPRESSION
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var ligne = _context.LignesCommande.Find(id);

            if (ligne != null)
            {
                _context.LignesCommande.Remove(ligne);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
