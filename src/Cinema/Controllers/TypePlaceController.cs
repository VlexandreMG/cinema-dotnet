using System.Globalization;
using Apj.Web;
using Cinema.Metier;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers;

/// <summary>Les pages <DU_SUJET>.</summary>
public class TypePlaceController : ApjController        // ApjController : il faut être connecté
{
    // ═══ 1. AFFICHER : la liste ═══
    [HttpGet("/TypePlace/liste")]
    public IActionResult Bobota()
    {
        ViewData["Liste"] = TypePlace.GetAll().Length;
        return View();                                // -> Views/TypePlace/Liste.cshtml
    }

    // ═══ 2. CRÉER, temps 1 : afficher le formulaire vide ═══
    // [HttpGet("/TypePlace/creer")]
    // public IActionResult Creer()
    // {
    //     var tp = new TypePlace();
    //     tp.
    //     return View();                                // -> Views/TypePlace/Creer.cshtml
    // }

    // ═══ 3. CRÉER, temps 2 : recevoir le formulaire envoyé ═══
    // [HttpPost("/TypePlace/creer")]
    // [ValidateAntiForgeryToken]                        // protection : le formulaire vient bien de ton site
    // public IActionResult Creer(string? <champTexte>, string? <champNombre>)
    // {
    //     // a) vérifier le FORMAT de ce qui est arrivé en texte
    //     string? propre = <champNombre>?.Replace(',', '.');
    //     if (!double.TryParse(propre, NumberStyles.Float, CultureInfo.InvariantCulture, out double <nombre>))
    //     {
    //         ViewData["Message"] = $"« {<champNombre>} » n'est pas un nombre valide.";
    //         return View();                            // on réaffiche le formulaire avec le message
    //     }

    //     // b) fabriquer l'objet et l'enregistrer (la classe vérifie le MÉTIER)
    //     var objet = new <CLASSE> { <ProprieteTexte> = <champTexte>, <ProprieteNombre> = <nombre> };
    //     try
    //     {
    //         Utilisateur.CreateObject(objet);
    //         ViewData["Message"] = $"Créé : {objet.Id}";
    //     }
    //     catch (Exception e)
    //     {
    //         ViewData["Message"] = "Erreur : " + e.Message;
    //     }
    //     return View();
    // }
}
