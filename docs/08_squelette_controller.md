# Squelette d'un contrôleur

Un modèle à copier pour chaque nouveau contrôleur, puis à remplir.
Les mots en `<MAJUSCULES_ENTRE_CHEVRONS>` sont à remplacer.

---

## 1. Rappel : ce que fait un contrôleur

```
le navigateur demande une adresse (/livre/liste)
        ↓
le CONTRÔLEUR : l'action liée à cette adresse
   - lit ce que l'utilisateur a envoyé
   - vérifie le FORMAT (« abc » n'est pas un nombre)
   - appelle les classes métier (elles vérifient le MÉTIER)
   - range le résultat dans ViewData
        ↓
la VUE (.cshtml) affiche ce qu'il y a dans ViewData
```

- **Un contrôleur par sujet** : `SalleController`, `TypePlaceController`, `FilmController`…
- **Pas de règle métier dans le contrôleur** : elles sont dans la classe (`CreateObject`), pour s'appliquer partout.

---

## 2. Les fichiers

```
src/Cinema/
├── Controllers/<SUJET>Controller.cs        ← le contrôleur
└── Views/<SUJET>/                          ← ses vues : le dossier porte le nom du contrôleur, sans "Controller"
    ├── Liste.cshtml
    └── Creer.cshtml
```

`return View()` cherche la vue qui porte **le nom de l'action**, dans le dossier du contrôleur.
L'action `Liste()` de `LivreController` affiche donc `Views/Livre/Liste.cshtml`.

---

## 3. Le squelette du contrôleur

Fichier : `src/Cinema/Controllers/<SUJET>Controller.cs`

```csharp
using System.Globalization;
using Apj.Web;
using Cinema.Metier;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Controllers;

/// <summary>Les pages <DU_SUJET>.</summary>
public class <SUJET>Controller : ApjController        // ApjController : il faut être connecté
{
    // ═══ 1. AFFICHER : la liste ═══
    [HttpGet("/<sujet>/liste")]
    public IActionResult Liste()
    {
        ViewData["Liste"] = <CLASSE>.GetAll();
        return View();                                // -> Views/<SUJET>/Liste.cshtml
    }

    // ═══ 2. CRÉER, temps 1 : afficher le formulaire vide ═══
    [HttpGet("/<sujet>/creer")]
    public IActionResult Creer()
    {
        return View();                                // -> Views/<SUJET>/Creer.cshtml
    }

    // ═══ 3. CRÉER, temps 2 : recevoir le formulaire envoyé ═══
    [HttpPost("/<sujet>/creer")]
    [ValidateAntiForgeryToken]                        // protection : le formulaire vient bien de ton site
    public IActionResult Creer(string? <champTexte>, string? <champNombre>)
    {
        // a) vérifier le FORMAT de ce qui est arrivé en texte
        string? propre = <champNombre>?.Replace(',', '.');
        if (!double.TryParse(propre, NumberStyles.Float, CultureInfo.InvariantCulture, out double <nombre>))
        {
            ViewData["Message"] = $"« {<champNombre>} » n'est pas un nombre valide.";
            return View();                            // on réaffiche le formulaire avec le message
        }

        // b) fabriquer l'objet et l'enregistrer (la classe vérifie le MÉTIER)
        var objet = new <CLASSE> { <ProprieteTexte> = <champTexte>, <ProprieteNombre> = <nombre> };
        try
        {
            Utilisateur.CreateObject(objet);
            ViewData["Message"] = $"Créé : {objet.Id}";
        }
        catch (Exception e)
        {
            ViewData["Message"] = "Erreur : " + e.Message;
        }
        return View();
    }
}
```

### Ce que chaque partie fait

| Partie | Rôle |
|---|---|
| `: ApjController` | la page exige un utilisateur connecté ; donne accès à `Utilisateur` |
| `[HttpGet("/adresse")]` | l'adresse tapée dans le navigateur, ou un lien |
| `[HttpPost("/adresse")]` | l'adresse où le formulaire est **envoyé** (bouton « Enregistrer ») |
| `[ValidateAntiForgeryToken]` | refuse un formulaire qui ne vient pas de ton site (sécurité) |
| paramètres de l'action | ASP.NET les remplit tout seul avec les champs du formulaire **de même nom** |
| `ViewData["..."]` | ce qu'on donne à la vue |
| `return View()` | affiche la vue |

### GET ou POST ?

| | GET | POST |
|---|---|---|
| Quand | ouvrir une page, cliquer un lien | envoyer un formulaire |
| Change la base ? | **jamais** | oui (créer, modifier, supprimer) |
| Si on rafraîchit la page | rien de grave | le navigateur demande s'il faut renvoyer |

Ta page `/test/creer` créait une salle en GET : à chaque rafraîchissement, une salle de plus.
**Règle : tout ce qui modifie la base passe par un POST**, derrière un bouton.

---

## 4. Les vues qui vont avec

### `Views/<SUJET>/Liste.cshtml`

```cshtml
@using Cinema.Metier
@{
    ViewData["Title"] = "<TITRE>";
    var liste = (<CLASSE>[])ViewData["Liste"]!;
}
<div class="content-wrapper">
    <h1><TITRE></h1>
    <p>@liste.Length élément(s).</p>
    <table class="table table-bordered">
        <thead>
            <tr><th>Id</th><th><COLONNE></th></tr>
        </thead>
        <tbody>
            @foreach (var x in liste)
            {
                <tr><td>@x.Id</td><td>@x.<PROPRIETE></td></tr>
            }
        </tbody>
    </table>
    <a class="btn btn-primary" href="/<sujet>/creer">Ajouter</a>
</div>
```

### `Views/<SUJET>/Creer.cshtml`

```cshtml
@{
    ViewData["Title"] = "Nouveau <SUJET>";
}
<div class="content-wrapper">
    <h1>Nouveau <SUJET></h1>

    @if (ViewData["Message"] != null)
    {
        <p class="alert alert-info">@ViewData["Message"]</p>
    }

    <form method="post" action="/<sujet>/creer">
        @Html.AntiForgeryToken()
        <div class="form-group">
            <label for="<champTexte>"><LIBELLE_TEXTE></label>
            <input class="form-control" id="<champTexte>" name="<champTexte>">
        </div>
        <div class="form-group">
            <label for="<champNombre>"><LIBELLE_NOMBRE></label>
            <input class="form-control" id="<champNombre>" name="<champNombre>">
        </div>
        <button type="submit" class="btn btn-primary">Enregistrer</button>
    </form>

    <a href="/<sujet>/liste">Retour à la liste</a>
</div>
```

Le lien entre le formulaire et l'action se fait **par le nom** :
`<input name="prix">` arrive dans le paramètre `string? prix` de l'action. Même orthographe des deux côtés.

### Rappels Razor

| Écriture | Sens |
|---|---|
| `@x.Nom` | afficher une valeur |
| `@if (...) { ... }` | condition (le `@` est obligatoire devant `if`, `foreach`) |
| `@foreach (var x in liste) { ... }` | boucle |
| `@{ ... }` | un bloc de C# (déclarer des variables) |
| `@Html.AntiForgeryToken()` | le jeton de sécurité, dans chaque `<form method="post">` |

Razor encode automatiquement ce qu'il affiche : un nom qui contient `<script>` s'affiche comme du texte, il ne s'exécute pas.

---

## 5. Liste de contrôle

- [ ] Le fichier s'appelle `<SUJET>Controller.cs` et la classe hérite de `ApjController`.
- [ ] Le `using Cinema.Metier;` est présent.
- [ ] Chaque action a une adresse (`[HttpGet]` / `[HttpPost]`) et finit par un `return`.
- [ ] Ce qui modifie la base est en **POST**, avec `[ValidateAntiForgeryToken]` et `@Html.AntiForgeryToken()`.
- [ ] Le contrôleur vérifie le **format** ; les règles **métier** sont dans la classe.
- [ ] L'appel à `Utilisateur.CreateObject(...)` est dans un `try / catch`, et le message d'erreur est affiché.
- [ ] Les `name` des `<input>` correspondent aux noms des paramètres de l'action.
- [ ] Les vues sont dans `Views/<SUJET>/`, avec le nom de l'action.
- [ ] `dotnet build` : 0 erreur, 0 avertissement.
- [ ] Testé dans le navigateur : la liste, une création valide, chaque cas refusé (format et métier).
