using Microsoft.AspNetCore.Mvc;
using E_commerce_platform.Data;
using E_commerce_platform.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace E_commerce_platform.Controllers
{
    // Contrôleur gérant l'authentification et les profils utilisateurs
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // -------------------- INSCRIPTION (REGISTER) --------------------

        // Affiche le formulaire d'inscription
        public IActionResult Register()
        {
            return View();
        }

        // Reçoit les données du formulaire d'inscription (Utilise directement le modèle Utilisateur)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Utilisateur model, string confirmPassword)
        {
            // Vérification manuelle de la confirmation du mot de passe 
            if (model.Password != confirmPassword)
            {
                ModelState.AddModelError("Password", "Les mots de passe ne correspondent pas.");
                return View(model);
            }

            // Pour l'inscription, on vérifie seulement les champs saisis
            if (string.IsNullOrEmpty(model.Nom) || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
            {
                TempData["Error"] = "Veuillez remplir tous les champs obligatoires.";
                return View(model);
            }

            if (_context.Utilisateurs.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                return View(model);
            }

            model.Role = "Client"; // Rôle par défaut

            _context.Utilisateurs.Add(model);
            _context.SaveChanges();

            var panier = new Panier { UtilisateurId = model.Id };
            _context.Paniers.Add(panier);
            _context.SaveChanges();

            ConnectUser(model);

            TempData["Success"] = "Inscription réussie !";
            return RedirectToAction("Index", "Home");
        }

        // -------------------- CONNEXION (LOGIN) --------------------

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email et mot de passe requis.");
                return View();
            }

            var utilisateur = _context.Utilisateurs
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (utilisateur == null)
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect.");
                return View();
            }

            ConnectUser(utilisateur);

            TempData["Success"] = $"Bienvenue, {utilisateur.Nom} !";

            return utilisateur.Role == "Admin"
                ? RedirectToAction("Index", "Produits")
                : RedirectToAction("Index", "Home");
        }

        // -------------------- DÉCONNEXION (LOGOUT) --------------------

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Déconnecté.";
            return RedirectToAction("Index", "Home");
        }

        // -------------------- PROFIL UTILISATEUR --------------------

        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var utilisateur = _context.Utilisateurs.Find(userId);
            return View(utilisateur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Utilisateur model, string newPassword, string confirmNewPassword)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var utilisateur = _context.Utilisateurs.Find(userId);
            if (utilisateur == null) return NotFound();

            // Vérification de l'email unique si changé
            if (!string.Equals(utilisateur.Email, model.Email, StringComparison.OrdinalIgnoreCase) &&
                _context.Utilisateurs.Any(u => u.Email == model.Email && u.Id != utilisateur.Id))
            {
                ModelState.AddModelError("Email", "Email déjà utilisé.");
                return View(model);
            }

            // Changement de mot de passe optionnel
            if (!string.IsNullOrEmpty(newPassword))
            {
                if (newPassword != confirmNewPassword)
                {
                    ModelState.AddModelError("", "Les nouveaux mots de passe ne correspondent pas.");
                    return View(utilisateur);
                }
                utilisateur.Password = newPassword;
            }

            utilisateur.Nom = model.Nom;
            utilisateur.Email = model.Email;
            utilisateur.Adresse = model.Adresse;
            utilisateur.Telephone = model.Telephone;

            _context.Utilisateurs.Update(utilisateur);
            _context.SaveChanges();

            HttpContext.Session.SetString("UserName", utilisateur.Nom);

            TempData["Success"] = "Profil mis à jour !";
            return RedirectToAction("Profile");
        }

        // -------------------- MÉTHODES PRIVÉES --------------------

        private void ConnectUser(Utilisateur u)
        {
            HttpContext.Session.SetInt32("UserId", u.Id);
            HttpContext.Session.SetString("UserName", u.Nom);
            HttpContext.Session.SetString("UserRole", u.Role);
        }
    }
}

