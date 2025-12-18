using E_commerce_platform.Data;
using Microsoft.EntityFrameworkCore;

// Point d'entrée de l'application .NET Core
var builder = WebApplication.CreateBuilder(args);

// Ajout des services au conteneur (Injection de dépendances)
// Permet d'utiliser le pattern Modèle-Vue-Contrôleur
builder.Services.AddControllersWithViews();

// Configuration de la gestion des sessions (pour stocker le panier, etc.)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // La session expire après 30 min d'inactivité
    options.Cookie.HttpOnly = true; // Empêche l'accès aux cookies via JavaScript (Sécurité)
    options.Cookie.IsEssential = true; // Le cookie est nécessaire au bon fonctionnement
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Enregistrement de la base de données avec Entity Framework Core
// On récupère la chaîne de connexion "DefaultConnection" depuis appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// TEST rapide de la connexion à la base SQL au démarrage
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        db.Database.CanConnect();
        Console.WriteLine(">>> 🎉 Connexion SQL OK !");
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ ERREUR DE CONNEXION SQL : " + ex.Message);
    }
}


// Configuration du pipeline HTTP (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // Redirige vers une page d'erreur en production
    app.UseHsts();
}

app.UseHttpsRedirection(); // Force l'utilisation du protocole sécurisé HTTPS
app.UseStaticFiles();      // Autorise l'accès aux fichiers (images, css, js) dans wwwroot

app.UseRouting();          // Définit comment les URLs sont associées aux contrôleurs

app.UseSession();          // Active le support des sessions (INDISPENSABLE pour le panier)

app.UseAuthorization();    // Gère les droits d'accès

// Définit le schéma d'URL par défaut : /NomControleur/NomAction/IdOptionnel
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); // Lance le serveur web

