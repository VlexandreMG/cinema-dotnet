# Écrire une classe en C#

Ce guide part de ce que tu connais en Java et montre l'équivalent en C#.
Les exemples utilisent une classe `Livre` qui n'existe pas dans le cinéma : à toi de faire `Salle` ensuite.

---

## 1. Le fichier

- **Une classe = un fichier**, qui porte le même nom : la classe `Livre` va dans `Livre.cs`.
- Le fichier se range dans un dossier. Le **namespace** suit les dossiers :

| Fichier | Namespace |
|---|---|
| `src/Cinema/Metier/Livre/Livre.cs` | `Cinema.Metier.Livre` |
| `src/Cinema/Controllers/AccueilController.cs` | `Cinema.Controllers` |

Le namespace est l'équivalent du `package` Java.

```csharp
namespace Cinema.Metier.Livre;      // Java : package livre;
```

Le `;` à la fin veut dire « tout le fichier est dans ce namespace ». Pas besoin d'accolades.

---

## 2. Les `using` (les import)

```csharp
using Apj.Bean;      // Java : import bean.*;
using Apj.Utils;     // Java : import utilitaire.*;
```

En C#, on importe un **namespace entier**, jamais une classe seule.
`System`, `System.Linq`, etc. sont déjà importés automatiquement (`ImplicitUsings` dans le `.csproj`).

---

## 3. La classe et l'héritage

```csharp
public class Livre : ClassMAPTable      // Java : public class Livre extends ClassMAPTable
{
}
```

- `:` remplace `extends` (et aussi `implements`).
- Une classe hérite d'**une seule** classe, comme en Java.

---

## 4. Les attributs : les propriétés

C'est **la plus grosse différence** avec Java.

En Java, il faut un attribut privé + un getter + un setter :

```java
private String titre;
public String getTitre() { return titre; }
public void setTitre(String titre) { this.titre = titre; }
```

En C#, une seule ligne, appelée **propriété** :

```csharp
public string? Titre { get; set; }
```

On l'utilise comme une variable, sans parenthèses :

```csharp
livre.Titre = "Le Petit Prince";          // Java : livre.setTitre("Le Petit Prince");
string? t = livre.Titre;                  // Java : String t = livre.getTitre();
```

### Les types

| Java | C# | Remarque |
|---|---|---|
| `String` | `string` | minuscule |
| `int` | `int` | |
| `double` | `double` | |
| `boolean` | `bool` | |
| `java.sql.Date` | `DateTime` | date **et** heure |

### Le `?` : « peut être vide (null) »

```csharp
public string? Titre { get; set; }        // peut être null
public double Prix { get; set; }          // jamais null : vaut 0 par défaut
public DateTime? DateSortie { get; set; } // date qui peut être vide
```

- Une colonne texte ou date qui peut être vide en base → mets `?`.
- Un nombre (`int`, `double`) sans `?` vaut `0` s'il n'est pas rempli, comme en Java.

Si tu oublies le `?` sur un `string`, le compilateur t'affiche un avertissement : c'est lui qui te protège des `NullPointerException`.

### Le nom des propriétés

- Commence **par une majuscule** : `Titre`, `Idauteur`, `Prix` (convention C#).
- Pour l'APJ : le nom doit être **celui de la colonne** de la table. La majuscule ne compte pas : `Idauteur` ↔ colonne `IDAUTEUR`.

---

## 5. Le constructeur

Même règle qu'en Java : même nom que la classe, pas de type de retour.

```csharp
public Livre()
{
    SetNomTable("LIVRE");      // Java : this.setNomTable("LIVRE");
}
```

`this.` n'est pas obligatoire en C#.

---

## 6. Les méthodes

Même idée qu'en Java, avec **une majuscule** au début du nom :

```csharp
public double PrixAvecTva()             // Java : public double prixAvecTva()
{
    return Prix * 1.2;
}
```

Une méthode d'une seule ligne peut s'écrire avec `=>` :

```csharp
public double PrixAvecTva() => Prix * 1.2;
```

C'est exactement la même chose, en plus court.

---

## 7. Redéfinir une méthode du parent : `override`

En Java, `@Override` est facultatif. En C#, **`override` est obligatoire** et fait partie de la déclaration :

```java
@Override
public String getAttributIDName() { return "id"; }
```

```csharp
public override string GetAttributIDName() => "id";
```

Et pour appeler la version du parent, **`base`** remplace `super` :

```csharp
return base.CreateObject(u, c);          // Java : return super.createObject(u, c);
```

---

## 8. Les erreurs : les exceptions

```csharp
if (Prix < 0)
{
    throw new Exception("Le prix ne peut pas être négatif.");
}
```

Différence avec Java : **pas de `throws Exception`** dans la déclaration des méthodes. N'importe quelle méthode peut lever une exception.

---

## 9. Une classe APJ : ce qu'il faut absolument

Une classe qui hérite de `ClassMAPTable` doit avoir :

| Élément | Pourquoi |
|---|---|
| une propriété par colonne | l'APJ fabrique le SQL à partir d'elles |
| un constructeur avec `SetNomTable(...)` | dire quelle table lire et écrire |
| `GetTuppleID()` | renvoyer la valeur de la clé primaire |
| `GetAttributIDName()` | donner le nom de la colonne clé primaire |
| `ConstruirePK(...)` (si la clé vient d'une séquence) | fabriquer l'identifiant : `PreparePk(prefixe, fonctionOracle)` puis `MakePK(c)` |

`GetTuppleID` et `GetAttributIDName` sont **`abstract`** dans `ClassMAPTable` : si tu les oublies, le compilateur refuse de compiler et te dit lesquelles manquent.

### Exemple complet : `Livre`

Table imaginaire `LIVRE (ID, TITRE, PRIX)`, identifiants `LIV000001`, fonction Oracle `GETSEQLIVRE`.

```csharp
using Apj.Bean;
using Apj.Utils;

namespace Cinema.Metier.Livre;

/// <summary>Un livre. Table LIVRE.</summary>
public class Livre : ClassMAPTable
{
    // ═══ LES COLONNES ═══
    public string? Id { get; set; }
    public string? Titre { get; set; }
    public double Prix { get; set; }

    // ═══ LA TABLE ═══
    public Livre()
    {
        SetNomTable("LIVRE");
    }

    // ═══ LA CLE PRIMAIRE ═══
    public override void ConstruirePK(Connexion c)
    {
        PreparePk("LIV", "GETSEQLIVRE");     // -> LIV000001, LIV000002...
        Id = MakePK(c);
    }

    public override string? GetTuppleID() => Id;
    public override string GetAttributIDName() => "id";
}
```

### Les commentaires `///`

`/// <summary>...</summary>` est l'équivalent de la Javadoc `/** ... */`.
VS Code affiche ce texte quand tu passes la souris sur la classe.
Les commentaires simples restent `//` et `/* ... */`.

---

## 10. Tester que la classe marche

Lancer `dotnet build` dans `src/Cinema` :

- **erreur** (rouge) : le code ne compile pas, il faut corriger. Lis le message : il donne le fichier, la ligne et la raison.
- **avertissement** (jaune) : ça compile, mais quelque chose est suspect (souvent un `?` oublié).

Puis vérifier qu'elle lit vraiment la base, par exemple depuis un contrôleur :

```csharp
var livres = (Livre[])CGenUtil.Rechercher(new Livre(), null, null, null, "");
// livres.Length = le nombre de lignes de la table
```

---

## Aide-mémoire Java → C#

| Java | C# |
|---|---|
| `package livre;` | `namespace Cinema.Metier.Livre;` |
| `import bean.ClassMAPTable;` | `using Apj.Bean;` |
| `extends` / `implements` | `:` |
| `private String x;` + get/set | `public string? X { get; set; }` |
| `obj.getX()` / `obj.setX(v)` | `obj.X` / `obj.X = v` |
| `String` / `boolean` | `string` / `bool` |
| `@Override` | `override` (obligatoire) |
| `super.methode()` | `base.Methode()` |
| `throws Exception` | rien |
| `/** Javadoc */` | `/// <summary>...</summary>` |
| `createObject`, `getNomTable` | `CreateObject`, `GetNomTable` (majuscule) |

---

## À toi

Écris `src/Cinema/Metier/Salle/Salle.cs` pour la table `SALLE (ID, NOM)`,
identifiants `SAL000016`..., fonction Oracle `GETSEQSALLE`. Puis montre-la-moi.
