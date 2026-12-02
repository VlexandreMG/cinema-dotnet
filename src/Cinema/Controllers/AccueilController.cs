using Apj.Web;
using Microsoft.AspNetCore.Mvc;
using Cinema.Metier;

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

    [HttpGet("/test")]
    public IActionResult Test() 
    {
        ViewData["NbSalles"] = Salle.GetAll().Length;
        return View();
    }

    [HttpGet("/test/creer")]
    public IActionResult Creer() 
    {
        var sa = new Salle();
        sa.Nom = " Salle D ";
        Utilisateur.CreateObject(sa);
        ViewData["Salle"] = sa.Nom;
        return View();
    }
}