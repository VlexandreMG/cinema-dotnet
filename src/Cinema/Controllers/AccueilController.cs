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

    [HttpGet("/test/suppr")]
    public IActionResult Suppr() 
    {
        var sa = new Salle();
        sa.Id = "SAL000019";
        Utilisateur.DeleteObject(sa);
        ViewData["Message"] = "La salle fut supprimer.";
        return View();
    }

    [HttpGet("/test/creer")]
    public IActionResult Creer() 
    {
        var sa = new Salle();
        sa.Nom = " ";
        Utilisateur.CreateObject(sa);
        ViewData["Salle"] = sa.Nom;
        return View();
    }
}