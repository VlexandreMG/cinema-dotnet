using Apj.Web;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers;

/// <summary>La page affichee juste apres la connexion.</summary>
public class AccueilController : ApjController
{
    [HttpGet("/accueil")]
    public IActionResult Index()
    {
        ViewData["Login"] = Utilisateur.GetUser()?.Loginuser;
        return View();
    }
}
