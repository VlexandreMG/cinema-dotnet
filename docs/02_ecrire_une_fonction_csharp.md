# Écrire une fonction (méthode) en C#

Même principe que le guide 01 : ce que tu connais en Java, puis l'équivalent en C#.
Les exemples utilisent encore la classe imaginaire `Livre` (`Id`, `Titre`, `Prix`).

---

## 1. L'anatomie d'une méthode

```java
public double prixAvecTva(double taux) {      // Java
    return prix * (1 + taux);
}
```

```csharp
public double PrixAvecTva(double taux)        // C#
{
    return Prix * (1 + taux);
}
```

Dans l'ordre :

| Partie | Exemple | Rôle |
|---|---|---|
| visibilité | `public` | qui peut l'appeler (`public`, `private`, `protected`) |
| type de retour | `double` | ce qu'elle renvoie ; `void` si rien |
| nom | `PrixAvecTva` | **majuscule au début** en C# |
| paramètres | `(double taux)` | ce qu'on lui donne |
| corps | `{ ... }` | ce qu'elle fait |

Seules différences avec Java : **la majuscule** au nom, et l'accolade `{` souvent à la ligne (c'est une habitude, pas une obligation).

---

## 2. Renvoyer une valeur ou non

```csharp
// renvoie quelque chose : return obligatoire
public bool EstGratuit()
{
    return Prix == 0;
}

// ne renvoie rien : void
public void Augmenter(double montant)
{
    Prix = Prix + montant;
}
```

Version courte avec `=>`, quand la méthode tient en une seule expression :

```csharp
public bool EstGratuit() => Prix == 0;
```

---

## 3. Les variables locales

```java
double total = 0;              // Java
String message = "Bonjour";
```

```csharp
double total = 0;              // C#, pareil
string message = "Bonjour";
var compteur = 0;              // var : le type est deviné (ici int)
```

`var` marche comme en Java 10+ : le type est fixé à la première affectation, on ne peut plus le changer.

---

## 4. Conditions et boucles : presque identiques

```csharp
if (Prix < 0)
{
    ...
}
else if (Prix == 0)
{
    ...
}
else
{
    ...
}

for (int i = 0; i < 10; i++) { ... }

foreach (Livre l in livres) { ... }      // Java : for (Livre l : livres)

while (condition) { ... }
```

Seul vrai changement : `foreach (... in ...)` au lieu de `for (... : ...)`.

---

## 5. Les chaînes de caractères

| Java | C# |
|---|---|
| `s.length()` | `s.Length` (propriété, pas de parenthèses) |
| `s.trim()` | `s.Trim()` |
| `s.toUpperCase()` | `s.ToUpper()` |
| `s.equals(autre)` | `s == autre` (en C#, `==` compare bien le texte) |
| `s.contains("x")` | `s.Contains("x")` |
| `"Prix : " + prix + " Ar"` | `$"Prix : {Prix} Ar"` |

Le `$"..."` (interpolation) met une valeur directement dans le texte entre `{ }`. C'est plus lisible que les `+` :

```csharp
throw new Exception($"Le livre {Titre} coûte {Prix} Ar, c'est trop cher.");
```

---

## 6. Lever une erreur

```csharp
public void Augmenter(double montant)
{
    if (montant <= 0)
    {
        throw new Exception("Le montant doit être positif.");
    }
    Prix = Prix + montant;
}
```

Comme en Java, `throw` arrête la méthode tout de suite. La différence : **pas de `throws Exception`** à déclarer.

Habitude à prendre : **les vérifications d'abord, le travail ensuite**. On commence par refuser les mauvais cas, puis le reste de la méthode ne traite que les cas valides.

---

## 7. Méthode d'objet ou méthode `static`

```csharp
// méthode d'OBJET : travaille sur CE livre-là (utilise Prix, Titre...)
public bool EstGratuit() => Prix == 0;
// appel : monLivre.EstGratuit()

// méthode STATIC : n'a pas besoin d'un livre précis
public static double ConvertirEnEuro(double ariary) => ariary / 5000;
// appel : Livre.ConvertirEnEuro(10000)
```

Même règle qu'en Java. Pour choisir, demande-toi : **est-ce que la méthode a besoin des attributs d'un objet ?** Si oui, méthode d'objet ; si non, `static`.

---

## 8. Plusieurs méthodes du même nom (surcharge)

Comme en Java, on peut avoir le même nom avec des paramètres différents :

```csharp
public void Augmenter(double montant) { ... }
public void Augmenter(double montant, string raison) { ... }
```

C# permet aussi les **valeurs par défaut**, ce qui évite souvent la surcharge :

```csharp
public void Augmenter(double montant, string raison = "aucune") { ... }

livre.Augmenter(500);              // raison = "aucune"
livre.Augmenter(500, "inflation");
```

---

## 9. Redéfinir une méthode de l'APJ

C'est ce que tu feras le plus souvent : ajouter une règle **avant** que l'APJ enregistre.

```java
@Override
public ClassMAPTable createObject(String u, Connection c) throws Exception {   // Java
    if (prix < 0) {
        throw new Exception("Prix négatif.");
    }
    return super.createObject(u, c);
}
```

```csharp
public override ClassMAPTable CreateObject(string u, Connexion c)              // C#
{
    if (Prix < 0)
    {
        throw new Exception("Prix négatif.");
    }
    return base.CreateObject(u, c);
}
```

- `override` : obligatoire.
- `base.CreateObject(u, c)` : fait le vrai travail de l'APJ (clé primaire, INSERT, historique).
  **Si tu l'oublies, rien n'est enregistré.**
- `u` : l'utilisateur connecté, `c` : la connexion à la base (avec sa transaction).

Les méthodes de l'APJ qu'on redéfinit souvent :

| Méthode | Appelée quand | Exemple de règle |
|---|---|---|
| `CreateObject(u, c)` | à la création | « le prix ne peut pas être négatif » |
| `UpdateObject(u, c)` | à la modification | « on ne change pas un livre déjà vendu » |
| `ValiderObject(u, c)` | au visa (classes `ClassEtat`) | « à la validation, générer la facture » |

---

## 10. Une méthode qui lit la base

Toujours **recevoir la connexion en paramètre**, pour rester dans la transaction de celui qui appelle :

```csharp
/// <summary>Les livres moins chers que le prix donné.</summary>
public static Livre[] MoinsChersQue(double prixMax, Connexion c)
{
    return (Livre[])CGenUtil.Rechercher(new Livre(), null, null, c, $" and prix < {prixMax}");
}
```

Et pour compter :

```csharp
public static int NombreDeLivres(Connexion c)
{
    object? n = CGenUtil.RechercherSimple("select count(*) from LIVRE", c);
    return Convert.ToInt32(n);
}
```

---

## 11. Une bonne méthode, c'est…

1. **Un seul rôle**, que son nom dit clairement : `CalculerTotal`, `VerifierDisponibilite`, `EstReservee`.
   Si tu as besoin de « et » pour décrire ce qu'elle fait, coupe-la en deux.
2. **Courte** : si elle dépasse un écran, il y a sans doute une deuxième méthode à sortir.
3. **Les vérifications en haut**, avec un message d'erreur qui dit à l'utilisateur quoi corriger.
4. **Un nom qui répond à la question** : une méthode qui renvoie `bool` commence par `Est...`, `A...`, `Peut...`
   (`EstGratuit()`, `PeutEtreSupprime()`), pour que `if (livre.EstGratuit())` se lise comme une phrase.

---

## Aide-mémoire Java → C#

| Java | C# |
|---|---|
| `public double calculer()` | `public double Calculer()` |
| `throws Exception` | rien |
| `@Override` | `override` (obligatoire) |
| `super.createObject(u, c)` | `base.CreateObject(u, c)` |
| `Connection c` | `Connexion c` |
| `for (Livre l : liste)` | `foreach (Livre l in liste)` |
| `s.length()` | `s.Length` |
| `s.equals(t)` | `s == t` |
| `"a" + x + "b"` | `$"a{x}b"` |
| `final` (variable) | `const` ou `readonly` |

---

## À toi

Ta règle « une salle doit avoir un nom » sera ta première méthode redéfinie (section 9).
Mais d'abord, comme convenu : envoie-moi ta phrase en français et tes trois cas (normal, limite, refusé).
