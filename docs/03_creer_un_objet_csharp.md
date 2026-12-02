# Créer un objet en C#

Toujours la même méthode : ce que tu connais en Java, puis l'équivalent en C#.
Les exemples utilisent la classe imaginaire `Livre` (`Id`, `Titre`, `Prix`) des guides 01 et 02.

---

## 1. `new`, comme en Java

```java
Livre livre = new Livre();          // Java
```

```csharp
Livre livre = new Livre();          // C#, identique
var livre = new Livre();            // C#, plus court : le type est deviné
```

`new Livre()` appelle le **constructeur** de la classe : dans notre cas, celui qui fait `SetNomTable("LIVRE")`.

---

## 2. Remplir l'objet

### À la Java, ligne par ligne

```java
Livre livre = new Livre();
livre.setTitre("Le Petit Prince");
livre.setPrix(15000);
```

```csharp
var livre = new Livre();
livre.Titre = "Le Petit Prince";
livre.Prix = 15000;
```

Pas de `set...()` : on affecte la **propriété** directement (voir guide 01, section 4).

### En une seule fois : l'initialiseur `{ }`

C# permet de remplir les propriétés **pendant** la création :

```csharp
var livre = new Livre
{
    Titre = "Le Petit Prince",
    Prix = 15000,
};
```

C'est exactement la même chose que la version ligne par ligne, en plus lisible.
Remarque : ce sont des **virgules** entre les propriétés, pas des points-virgules.

Sur une ligne, pour un objet court :

```csharp
var livre = new Livre { Titre = "Le Petit Prince", Prix = 15000 };
```

---

## 3. Un constructeur avec paramètres

Si la classe en a un :

```csharp
public Livre(string titre, double prix)
{
    SetNomTable("LIVRE");
    Titre = titre;
    Prix = prix;
}
```

```csharp
var livre = new Livre("Le Petit Prince", 15000);
```

Comme en Java. Mais en C#, on en a rarement besoin : l'initialiseur `{ }` fait le même travail sans écrire de constructeur.

**Attention pour l'APJ** : une classe métier doit **toujours garder un constructeur sans paramètre** (`public Livre()`).
L'APJ crée lui-même des objets vides quand il lit la base, et il utilise celui-là.

---

## 4. Utiliser l'objet

```csharp
string? t = livre.Titre;               // lire une propriété
livre.Prix = 18000;                    // la modifier
bool gratuit = livre.EstGratuit();     // appeler une méthode d'objet
```

Et une méthode `static` s'appelle sur **la classe**, pas sur un objet :

```csharp
Livre[] tous = Livre.GetAll();         // pas besoin de new Livre()
```

---

## 5. `null` : l'objet qui n'existe pas

```csharp
Livre? livre = null;                   // le ? : peut ne rien contenir
livre.Titre = "X";                     // ERREUR à l'exécution : NullReferenceException
```

C'est le `NullPointerException` de Java. Pour se protéger :

```csharp
if (livre != null)
{
    livre.Titre = "X";
}

string? t = livre?.Titre;              // ?. : donne null au lieu de planter
```

Une recherche qui peut ne rien trouver renvoie souvent `null` :

```csharp
var livre = (Livre?)new Livre().GetById("LIV000001", null, c);
if (livre == null)
{
    throw new Exception("Livre introuvable.");
}
```

---

## 6. Plusieurs objets

### Un tableau (taille fixe)

```csharp
Livre[] livres = new Livre[3];         // 3 cases vides (null)
livres[0] = new Livre { Titre = "A" };

Livre[] livres2 =                      // rempli directement
{
    new Livre { Titre = "A" },
    new Livre { Titre = "B" },
};

int n = livres2.Length;                // Java : livres2.length
```

### Une liste (taille variable)

```java
List<Livre> liste = new ArrayList<>();   // Java
liste.add(livre);
int n = liste.size();
```

```csharp
var liste = new List<Livre>();           // C#
liste.Add(livre);
int n = liste.Count;                     // Count pour une liste, Length pour un tableau
```

### Parcourir

```csharp
foreach (Livre l in livres)
{
    Console.WriteLine(l.Titre);
}
```

---

## 7. Un objet est une référence

Comme en Java, une variable ne **contient** pas l'objet, elle **pointe** vers lui :

```csharp
var a = new Livre { Titre = "A" };
var b = a;               // b pointe vers LE MÊME livre
b.Titre = "B";
// a.Titre vaut aussi "B" !
```

C'est important pour l'APJ : quand tu passes ta salle à `CreateObject`, c'est **la même salle** qui est modifiée.
Après la création, ton objet contient l'`Id` généré par la base.

---

## 8. Avec l'APJ : créer en mémoire ≠ enregistrer en base

C'est la confusion la plus courante :

```csharp
var livre = new Livre { Titre = "Le Petit Prince", Prix = 15000 };
```

Cette ligne crée le livre **seulement dans la mémoire du programme**. La base n'en sait rien.
Si le programme s'arrête, il disparaît.

Pour l'**enregistrer** dans la base, on le donne à l'utilisateur connecté :

```csharp
// dans un contrôleur qui hérite de ApjController
var livre = new Livre { Titre = "Le Petit Prince", Prix = 15000 };
Utilisateur.CreateObject(livre);
// ici, livre.Id contient l'identifiant fabriqué (LIV000001...)
```

`Utilisateur.CreateObject(...)` fait tout le travail, dans une transaction :
1. vérifie les droits de l'utilisateur ;
2. appelle **ta** méthode `CreateObject` de la classe (tes vérifications) ;
3. fabrique l'identifiant (`ConstruirePK`) ;
4. fait l'`INSERT` et écrit l'historique ;
5. valide (`Commit`), ou annule tout en cas d'erreur.

| Ce que tu écris | Ce qui se passe |
|---|---|
| `new Livre { ... }` | un objet en mémoire |
| `Utilisateur.CreateObject(livre)` | l'objet est enregistré en base |
| `Utilisateur.UpdateObject(livre)` | ses modifications sont enregistrées |
| `Utilisateur.DeleteObject(livre)` | il est supprimé de la base |

### Attraper l'erreur

Si ta règle refuse l'objet (`throw`), l'erreur remonte jusqu'à l'action. Pour l'afficher proprement :

```csharp
try
{
    Utilisateur.CreateObject(livre);
    ViewData["Message"] = $"Livre créé : {livre.Id}";
}
catch (Exception e)
{
    ViewData["Message"] = "Erreur : " + e.Message;
}
```

`e.Message` contient le texte que tu as mis dans ton `throw new Exception("...")`.

---

## Aide-mémoire Java → C#

| Java | C# |
|---|---|
| `Livre l = new Livre();` | `var l = new Livre();` |
| `l.setTitre("A");` | `l.Titre = "A";` |
| `l.getTitre()` | `l.Titre` |
| (rien d'équivalent) | `new Livre { Titre = "A", Prix = 10 }` |
| `tableau.length` | `tableau.Length` |
| `new ArrayList<>()` | `new List<Livre>()` |
| `liste.add(x)` / `liste.size()` | `liste.Add(x)` / `liste.Count` |
| `for (Livre l : liste)` | `foreach (Livre l in liste)` |
| `NullPointerException` | `NullReferenceException` |
| `e.getMessage()` | `e.Message` |

---

## À toi

Ton action de test `/test/creer` : crée une `Salle` avec l'initialiseur `{ }`, enregistre-la avec
`Utilisateur.CreateObject(...)`, et affiche son `Id` ou le message d'erreur (section 8).
