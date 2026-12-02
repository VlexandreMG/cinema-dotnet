# Conversions : Parse, TryParse, cast

Transformer une valeur d'un type à un autre : du texte en nombre, un nombre en texte, un `object` en `Salle[]`…
Toujours avec Java en face.

---

## 1. Texte → nombre : `Parse`

```java
int n = Integer.parseInt("42");               // Java
double d = Double.parseDouble("15.5");
```

```csharp
int n = int.Parse("42");                       // C#
double d = double.Parse("15.5", CultureInfo.InvariantCulture);
```

Le principe : `type.Parse(texte)`.

| Java | C# |
|---|---|
| `Integer.parseInt(s)` | `int.Parse(s)` |
| `Long.parseLong(s)` | `long.Parse(s)` |
| `Double.parseDouble(s)` | `double.Parse(s, CultureInfo.InvariantCulture)` |
| `Boolean.parseBoolean(s)` | `bool.Parse(s)` |

### Le piège : `Parse` plante si le texte est mauvais

```csharp
int.Parse("abc");     // FormatException
int.Parse("");        // FormatException
int.Parse(null);      // ArgumentNullException
int.Parse("12.5");    // FormatException : pas un entier
```

Comme `NumberFormatException` en Java. **N'utilise `Parse` que si tu es sûr du texte.**
Pour ce qu'un utilisateur a tapé, utilise `TryParse`.

---

## 2. Texte → nombre, sans planter : `TryParse`

```csharp
if (int.TryParse(saisie, out int n))
{
    // ça a marché : n contient le nombre
}
else
{
    // ce n'était pas un nombre : pas de plantage
}
```

- `TryParse` renvoie `true` si la conversion a marché, `false` sinon.
- `out int n` déclare la variable `n` et la remplit si ça a marché (sinon elle vaut `0`).
- Il accepte `null` et `""` sans planter : il renvoie simplement `false`.

Exemple complet, avec un message clair :

```csharp
if (!double.TryParse(saisie, NumberStyles.Float, CultureInfo.InvariantCulture, out double prix))
{
    throw new Exception($"« {saisie} » n'est pas un prix valide.");
}
// ici, prix est un vrai nombre
```

C'est l'équivalent Java de `try { Integer.parseInt(s) } catch (NumberFormatException e) { ... }`, en plus simple.

---

## 3. Le piège de la virgule (très important à Madagascar et en France)

En français, on écrit `15,5`. En informatique, on écrit `15.5`.
`double.Parse` **sans précision** utilise la langue de l'ordinateur, ce qui donne des surprises :

```csharp
double.Parse("15.5")   // sur un ordinateur réglé en français : peut donner 155, ou planter !
```

Deux bonnes pratiques :

```csharp
using System.Globalization;   // en haut du fichier

// le format "informatique" (point), le même sur tous les ordinateurs
double.Parse("15.5", CultureInfo.InvariantCulture);

// accepter la virgule ET le point dans une saisie
string propre = saisie.Replace(',', '.');
double.TryParse(propre, NumberStyles.Float, CultureInfo.InvariantCulture, out double d);
```

L'APJ fait déjà ce travail pour toi :

```csharp
using Apj.Utils;

double d = Utilitaire.StringToDouble("1 500,50");   // 1500.5 ; 0 si illisible
int n = Utilitaire.StringToInt("42");               // 42 ; 0 si illisible
```

Pratique, mais attention : ces deux fonctions renvoient **0** quand le texte est illisible.
Tu ne sais donc pas si l'utilisateur a tapé « 0 » ou « abc ». Quand la différence compte, utilise `TryParse`.

---

## 4. Nombre → texte : `ToString`

```java
String s = String.valueOf(42);           // Java
String s2 = Integer.toString(42);
```

```csharp
string s = 42.ToString();                // C#
string s2 = $"{42}";                     // ou avec l'interpolation
```

Avec un format :

```csharp
double prix = 15000.5;
prix.ToString("N2")          // "15 000,50"  (séparateur de milliers, 2 décimales)
prix.ToString("0.00")        // "15000,50"
prix.ToString("0")           // "15001"      (arrondi)
$"{prix:N2} Ar"              // "15 000,50 Ar"

int n = 7;
n.ToString("D6")             // "000007"     (complété avec des zéros)
```

---

## 5. Nombre → autre nombre : le cast `(type)`

Pareil qu'en Java :

```csharp
double d = 15.9;
int n = (int)d;              // 15 : la partie décimale est COUPÉE, pas arrondie

int a = 7;
double b = a;                // pas besoin de cast : int → double ne perd rien
```

Pour arrondir au lieu de couper :

```csharp
int arrondi = (int)Math.Round(15.9);     // 16
```

Piège de la division, comme en Java :

```csharp
int total = 7, nb = 2;
double moyenne = total / nb;             // 3 ! (division entière, puis conversion)
double moyenne2 = (double)total / nb;    // 3.5
```

---

## 6. Objet → autre type : le cast d'objets

C'est ce que tu fais avec l'APJ :

```csharp
object[] res = CGenUtil.Rechercher(new Salle(), null, null, c, "");
Salle[] salles = (Salle[])res;
```

`Rechercher` renvoie un `object[]` (un tableau « de n'importe quoi »), car il fonctionne pour toutes les classes.
Toi, tu sais que c'est un tableau de `Salle` : le cast `(Salle[])` le dit au compilateur.
Si tu te trompes (`(Film[])res`), ça plante à l'exécution : `InvalidCastException` (= `ClassCastException` en Java).

### `is` : vérifier le type avant

```java
if (o instanceof Salle) {                     // Java
    Salle s = (Salle) o;
}
```

```csharp
if (o is Salle s)                             // C# : vérifie ET convertit en une ligne
{
    // ici, s est une Salle
}
```

### `as` : convertir ou obtenir null

```csharp
Salle? s = o as Salle;      // une Salle, ou null si o n'en est pas une (pas de plantage)
```

| Écriture | Si le type est faux |
|---|---|
| `(Salle)o` | plante (`InvalidCastException`) |
| `o as Salle` | donne `null` |
| `o is Salle s` | renvoie `false`, `s` n'est pas utilisable |

---

## 7. `Convert` : le couteau suisse

```csharp
int n = Convert.ToInt32(valeur);
double d = Convert.ToDouble(valeur);
string s = Convert.ToString(valeur);
```

Utile quand la valeur est un `object` venu de la base, par exemple un `count(*)` :

```csharp
object? n = CGenUtil.RechercherSimple("select count(*) from SALLE", c);
int nombre = Convert.ToInt32(n);
```

Différence avec `int.Parse` : `Convert.ToInt32(null)` donne `0` au lieu de planter.
Mais `Convert.ToInt32("abc")` plante quand même.

---

## 8. Quelle méthode choisir ?

| Situation | À utiliser |
|---|---|
| Texte tapé par l'utilisateur | `TryParse` (ou `Utilitaire.StringToDouble` si 0 par défaut convient) |
| Texte dont tu es sûr (une constante) | `Parse` |
| Nombre décimal avec point ou virgule | `TryParse` + `CultureInfo.InvariantCulture` + `Replace(',', '.')` |
| Valeur `object` venue de la base | `Convert.ToInt32` / `Convert.ToDouble` |
| Résultat de `CGenUtil.Rechercher` | cast `(Salle[])` |
| « Est-ce que c'est une Salle ? » | `is` |
| `double` → `int` | cast `(int)` (coupe) ou `Math.Round` (arrondit) |
| Nombre → texte affiché | `ToString("N2")` ou `$"{x:N2}"` |

---

## Aide-mémoire Java → C#

| Java | C# |
|---|---|
| `Integer.parseInt(s)` | `int.Parse(s)` |
| `Double.parseDouble(s)` | `double.Parse(s, CultureInfo.InvariantCulture)` |
| `try { parseInt } catch (NumberFormatException)` | `int.TryParse(s, out int n)` |
| `String.valueOf(n)` | `n.ToString()` |
| `String.format("%.2f", d)` | `d.ToString("0.00")` ou `$"{d:0.00}"` |
| `(int) d` | `(int)d` |
| `(Salle) o` | `(Salle)o` |
| `o instanceof Salle` | `o is Salle` |
| (rien) | `o as Salle` |
| `NumberFormatException` | `FormatException` |
| `ClassCastException` | `InvalidCastException` |
