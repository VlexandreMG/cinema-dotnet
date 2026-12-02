# Les types et la généralisation

Deux questions liées :
1. **Connaître le type d'une valeur** : « est-ce un `string` ? un `double` ? une `Salle` ? »
2. **Écrire du code général**, qui marche pour plusieurs types à la fois : c'est ce que fait l'APJ avec toutes tes classes.

Toujours avec Java en face.

---

## Partie 1 : connaître le type d'une valeur

### 1. `object` : le type « n'importe quoi »

```java
Object o = "Bonjour";        // Java
```

```csharp
object o = "Bonjour";        // C#
object o2 = 42;
object o3 = new Salle();
```

Tout, en C#, est un `object` : texte, nombre, date, tes classes.
Une variable `object` peut donc contenir n'importe quoi… mais tu ne sais plus ce qu'il y a dedans.
C'est là qu'on a besoin de tester le type.

Exemple avec l'APJ : `CGenUtil.RechercherSimple(...)` renvoie un `object?`, car une requête peut ramener un nombre, un texte, une date…

### 2. `is` : « est-ce que c'est un… ? »

```java
if (o instanceof String) { ... }              // Java
```

```csharp
if (o is string) { ... }                      // C#
if (o is double) { ... }
if (o is Salle) { ... }
```

Et le plus utile : **tester et convertir en même temps** :

```csharp
if (o is string texte)
{
    // ici, texte est un string, on peut faire texte.Length, texte.Trim()...
}
else if (o is double nombre)
{
    // ici, nombre est un double
}
```

### 3. `switch` sur le type

Quand il y a plusieurs possibilités :

```csharp
string Decrire(object? valeur)
{
    switch (valeur)
    {
        case null:
            return "rien";
        case string s:
            return $"un texte de {s.Length} caractères";
        case int n:
            return $"un entier : {n}";
        case double d:
            return $"un nombre à virgule : {d}";
        case DateTime date:
            return $"une date : {date:dd/MM/yyyy}";
        case Salle salle:
            return $"la salle {salle.Nom}";
        default:
            return "autre chose";
    }
}
```

Version courte (même chose) :

```csharp
string Decrire(object? valeur) => valeur switch
{
    null => "rien",
    string s => $"un texte de {s.Length} caractères",
    int n => $"un entier : {n}",
    double d => $"un nombre à virgule : {d}",
    _ => "autre chose",          // _ = default
};
```

**Attention à l'ordre** : on teste du plus précis au plus général. `case object` en premier attraperait tout.

### 4. `GetType()` et `typeof` : le nom exact du type

```csharp
object o = 15.5;
Type t = o.GetType();          // le type de la VALEUR (Java : o.getClass())
string nom = t.Name;           // "Double"

Type t2 = typeof(Salle);       // le type d'une CLASSE (Java : Salle.class)

if (o.GetType() == typeof(double)) { ... }
```

Différence avec `is` :

```csharp
Salle s = new Salle();
s is ClassMAPTable                          // true  : une Salle EST une ClassMAPTable (héritage)
s.GetType() == typeof(ClassMAPTable)        // false : son type exact est Salle
```

En pratique, **utilise `is`** : c'est presque toujours ce que tu veux.
`GetType()` sert surtout à afficher le nom du type, ou pour des cas très précis.

### 5. Les types « peut être null » : `int?`, `double?`

```csharp
double? remise = null;
if (remise is double r) { ... }         // vrai seulement s'il y a une valeur
if (remise.HasValue) { ... }            // même chose
```

---

## Partie 2 : la généralisation

Écrire **une seule fois** du code qui marche pour plusieurs types.
Il y a trois outils, du plus simple au plus avancé.

### 6. L'héritage : « une Salle EST une ClassMAPTable »

Tu l'utilises déjà :

```csharp
public class Salle : ClassMAPTable { ... }
public class TypePlace : ClassMAPTable { ... }
```

Grâce à ça, une méthode qui accepte une `ClassMAPTable` accepte **toutes** tes classes :

```csharp
// dans UserEJB (l'APJ)
public object CreateObject(ClassMAPTable o) { ... }

Utilisateur.CreateObject(new Salle { ... });        // marche
Utilisateur.CreateObject(new TypePlace { ... });    // marche aussi
```

L'APJ ne connaît pas tes classes, et pourtant il sait toutes les enregistrer.

### 7. Le polymorphisme : `virtual` / `override`

Même appel, comportement différent selon l'objet réel :

```csharp
// dans ClassMAPTable (l'APJ)
public virtual ClassMAPTable CreateObject(string u, Connexion c) { ... }   // virtual : peut être redéfinie

// dans ta Salle
public override ClassMAPTable CreateObject(string u, Connexion c) { ... }  // override : redéfinie
```

Quand l'APJ appelle `o.CreateObject(u, c)` sur un `o` qui est une `Salle`, c'est **la version de `Salle`** qui s'exécute.
C'est comme ça que ta règle « une salle doit avoir un nom » est appliquée sans que l'APJ la connaisse.

| C# | Java | Sens |
|---|---|---|
| `virtual` | (par défaut en Java) | « les classes filles PEUVENT redéfinir » |
| `override` | `@Override` | « je redéfinis » |
| `abstract` | `abstract` | « les classes filles DOIVENT redéfinir » |

C'est pour ça que `GetTuppleID` et `GetAttributIDName` sont obligatoires : elles sont `abstract` dans `ClassMAPTable`.

**Différence avec Java** : en Java, toute méthode peut être redéfinie. En C#, seulement celles marquées `virtual` ou `abstract`.

### 8. Les interfaces : « sait faire telle chose »

Une interface est une liste de méthodes qu'une classe **promet** d'avoir, sans dire comment :

```csharp
public interface IPayable
{
    double Montant();
}

public class Reservation : ClassMere, IPayable
{
    public double Montant() => Montanttotal;
}

public class Achat : ClassEtat, IPayable
{
    public double Montant() => Prix;
}
```

Puis du code général pour « tout ce qui se paie » :

```csharp
double Total(IPayable[] elements)
{
    double total = 0;
    foreach (var e in elements) total += e.Montant();
    return total;
}
```

Comme en Java. Par convention, les interfaces C# commencent par **`I`** (`IPayable`, `IComparable`...).
Une classe hérite d'**une** seule classe, mais peut avoir **plusieurs** interfaces.

### 9. Les génériques : `<T>`

Les génériques permettent d'écrire du code où **le type est un paramètre**.

Tu les connais déjà par les listes :

```java
List<Salle> salles = new ArrayList<>();       // Java
```

```csharp
List<Salle> salles = new List<Salle>();       // C#
List<double> prix = new List<double>();
Dictionary<string, int> stock = new Dictionary<string, int>();   // Java : Map<String, Integer>
```

`List<T>` est écrit **une fois**, et marche pour n'importe quel `T`.

#### Écrire ta propre méthode générique

```csharp
// renvoie le premier élément, ou une erreur claire si le tableau est vide
public static T Premier<T>(T[] tableau, string quoi)
{
    if (tableau.Length == 0)
    {
        throw new Exception($"Aucun(e) {quoi} trouvé(e).");
    }
    return tableau[0];
}

Salle s = Premier(Salle.GetAll(), "salle");
TypePlace t = Premier(TypePlace.GetAll(), "type de place");
```

`T` est remplacé par `Salle`, puis par `TypePlace`. Une seule méthode, aucun cast.

#### Limiter `T` avec `where`

```csharp
public static T[] Tous<T>(Connexion c) where T : ClassMAPTable, new()
{
    return (T[])CGenUtil.Rechercher(new T(), null, null, c, "");
}

Salle[] salles = Tous<Salle>(c);
TypePlace[] types = Tous<TypePlace>(c);
```

- `where T : ClassMAPTable` : `T` doit être une classe de l'APJ ;
- `new()` : `T` doit avoir un constructeur sans paramètre (pour pouvoir écrire `new T()`).

Java : `<T extends ClassMAPTable>`.

L'APJ en contient déjà une : `CGenUtil.Rechercher<T>(critere, c, apresWhere)`, qui évite le cast :

```csharp
Salle[] salles = CGenUtil.Rechercher(new Salle(), c, "");     // T est deviné : Salle
```

---

## 10. Quand utiliser quoi ?

| Je veux… | Outil |
|---|---|
| savoir ce que contient un `object` | `is` / `switch` sur le type |
| afficher le nom d'un type | `GetType().Name` |
| qu'une méthode accepte toutes mes classes métier | héritage (paramètre `ClassMAPTable`) |
| qu'une classe ait son propre comportement dans du code commun | `virtual` / `override` |
| traiter ensemble des classes sans parent commun | interface |
| une méthode / une collection qui marche pour n'importe quel type, sans cast | génériques `<T>` |

**Conseil de débutant** : ne généralise pas trop tôt.
Écris d'abord le code pour **une** classe. Quand tu te surprends à écrire **la même chose pour la troisième fois**,
c'est le moment de généraliser. Avant, tu ne sais pas encore ce qui est vraiment commun.

---

## Aide-mémoire Java → C#

| Java | C# |
|---|---|
| `Object` | `object` |
| `o instanceof String` | `o is string` |
| `if (o instanceof Salle) { Salle s = (Salle) o; }` | `if (o is Salle s) { }` |
| `o.getClass()` | `o.GetType()` |
| `Salle.class` | `typeof(Salle)` |
| `extends` | `:` |
| `implements` | `:` |
| (toutes les méthodes) | `virtual` |
| `@Override` | `override` |
| `<T extends ClassMAPTable>` | `<T> ... where T : ClassMAPTable` |
| `Map<String, Integer>` | `Dictionary<string, int>` |
