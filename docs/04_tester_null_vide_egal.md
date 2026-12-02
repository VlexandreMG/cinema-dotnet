# Tester : null, vide, égal

Les tests qui évitent les erreurs bêtes : « est-ce que ça existe ? », « est-ce que c'est vide ? », « est-ce que c'est pareil ? ».
Toujours avec Java en face, et la classe imaginaire `Livre` (`Id`, `Titre`, `Prix`, `DateSortie`).

---

## 1. `null` : « il n'y a rien »

`null` veut dire : la variable ne pointe vers **aucun objet**.

```csharp
if (livre == null) { ... }       // pareil qu'en Java
if (livre != null) { ... }

if (livre is null) { ... }       // autre écriture, même sens
if (livre is not null) { ... }
```

`== null` et `is null` font la même chose. Choisis-en une et garde-la.

### Pourquoi c'est vital

Utiliser un objet `null` fait planter le programme :

```csharp
Livre? livre = null;
string t = livre.Titre;          // NullReferenceException (= NullPointerException en Java)
```

**Règle : avant d'utiliser quelque chose qui PEUT être null, on vérifie.**

---

## 2. Le `?` dans les types : le compilateur t'aide

```csharp
string? titre;      // peut être null
string titre2;      // ne devrait jamais être null
Livre? livre;       // peut être null
```

Quand tu utilises une variable `?` sans vérifier, VS Code la souligne en **jaune** :

```
warning CS8602: Déréférencement d'une éventuelle référence null.
```

**Ne l'ignore pas** : c'est le compilateur qui te dit « ici, ça peut planter ». C'est une erreur bête évitée d'avance.

---

## 3. Les raccourcis anti-null

### `?.` : « si ce n'est pas null, alors… »

```csharp
string? t = livre?.Titre;          // null si livre est null, sinon le titre
int? longueur = titre?.Length;     // null si titre est null
titre = titre?.Trim();             // nettoie seulement si titre existe
```

Java : `livre != null ? livre.getTitre() : null`

### `??` : « sinon, cette valeur par défaut »

```csharp
string affiche = titre ?? "(sans titre)";      // si titre est null, "(sans titre)"
double prix = prixSaisi ?? 0;
```

Java : `titre != null ? titre : "(sans titre)"`

Les deux ensemble, très courant :

```csharp
string login = Utilisateur.GetUser()?.Loginuser ?? "inconnu";
```

« le login de l'utilisateur, s'il y en a un ; sinon "inconnu" ».

### `??=` : « remplis seulement si c'est vide »

```csharp
titre ??= "(sans titre)";          // si titre est null, on lui donne une valeur
```

### `!` : « fais-moi confiance, ce n'est pas null » — **À ÉVITER**

```csharp
string t = livre!.Titre;           // fait taire l'avertissement
```

Le `!` ne vérifie **rien**, il fait juste taire le compilateur. Si `livre` est null, ça plante quand même.
Ne l'utilise que si tu es **certain** que ce n'est pas null (par exemple juste après l'avoir vérifié).

---

## 4. Les chaînes : null, vide, espaces

Une chaîne peut être dans 4 états, et ce ne sont **pas** les mêmes :

| Valeur | Description |
|---|---|
| `null` | pas de chaîne du tout |
| `""` | une chaîne vide (longueur 0) |
| `"   "` | des espaces (longueur 3) |
| `"Salle A"` | du vrai texte |

| Test | `null` | `""` | `"   "` | `"Salle A"` |
|---|---|---|---|---|
| `s == null` | vrai | faux | faux | faux |
| `s == ""` | faux | vrai | faux | faux |
| `s.Length == 0` | **PLANTE** | vrai | faux | faux |
| `string.IsNullOrEmpty(s)` | vrai | vrai | **faux** | faux |
| `string.IsNullOrWhiteSpace(s)` | vrai | vrai | vrai | faux |

À retenir :
- **`s.Length` plante si `s` est null** : vérifie le null avant, ou utilise les fonctions `string.`.
- **`IsNullOrEmpty` laisse passer les espaces** (c'était le bug de ta salle).
- Pour « l'utilisateur n'a rien écrit d'utile » : **`string.IsNullOrWhiteSpace`**.
- Ces fonctions s'écrivent **`string.Fonction(s)`**, pas `s.Fonction()` : c'est justement ce qui leur permet de tester un `s` null sans planter.

`string.Empty` est une autre façon d'écrire `""`.

---

## 5. Comparer des chaînes

```csharp
if (titre == "Le Petit Prince") { ... }          // compare le TEXTE
```

**Différence importante avec Java** : en Java, `==` sur des `String` compare les références (piège classique, il faut `.equals()`).
En C#, **`==` compare bien le texte**. Tu peux l'utiliser sans risque, et il gère le null :

```csharp
string? a = null;
bool b = a == "x";                // false, pas de plantage
```

### Sans tenir compte des majuscules

```java
a.equalsIgnoreCase(b)                                        // Java
```

```csharp
string.Equals(a, b, StringComparison.OrdinalIgnoreCase)      // C#
```

Aussi :

```csharp
titre.Contains("prince", StringComparison.OrdinalIgnoreCase)
titre.StartsWith("Le")
titre.EndsWith("Prince")
```

Attention : ces trois-là s'appellent **sur** `titre` : ils plantent si `titre` est null (pense à `?.`).

---

## 6. Les nombres

```csharp
if (Prix == 0) { ... }
if (Prix > 0 && Prix <= 100000) { ... }    // entre 0 (exclu) et 100 000 (inclus)
```

`&&` = ET, `||` = OU, `!` = NON, comme en Java.

### Un nombre ne peut pas être null… sauf avec `?`

```csharp
double prix;          // jamais null : vaut 0 par défaut
double? remise;       // peut être null : « pas de remise renseignée »
```

Pour un `double?` :

```csharp
if (remise.HasValue) { ... }          // = remise != null
double r = remise.Value;              // la valeur ; PLANTE si null
double r2 = remise ?? 0;              // mieux : 0 si null
```

**Piège** : `double prix` vaut `0` si rien n'a été saisi. Tu ne peux donc pas distinguer « l'utilisateur a mis 0 » de « l'utilisateur n'a rien mis ».
Si la différence compte, il faut `double?`.

### Piège des nombres à virgule

```csharp
0.1 + 0.2 == 0.3       // FAUX ! (0.30000000000000004)
```

Pareil qu'en Java. Pour de l'argent, on compare avec une petite tolérance, ou on arrondit :

```csharp
Math.Abs(a - b) < 0.001
Math.Round(total, 2) == 30000
```

---

## 7. Les dates

```csharp
DateTime? dateSortie;

if (dateSortie == null) { ... }                       // pas de date
if (dateSortie < DateTime.Today) { ... }              // dans le passé
if (dateSortie.HasValue && dateSortie.Value.Date == DateTime.Today) { ... }   // aujourd'hui
```

- `DateTime.Today` = aujourd'hui à 00:00.
- `DateTime.Now` = maintenant, avec l'heure.
- `.Date` = la même date, heure remise à 00:00 : indispensable pour comparer des **jours**.

**Piège** : `DateTime.Now == DateTime.Today` est presque toujours faux (l'heure diffère).

---

## 8. Tableaux et listes : vide ou pas ?

```csharp
Livre[] livres = ...;

if (livres.Length == 0) { ... }          // tableau vide
if (liste.Count == 0) { ... }            // liste vide
```

Un tableau peut être **vide** (0 élément) ou **null** (pas de tableau) : ce n'est pas pareil.

```csharp
if (livres == null || livres.Length == 0) { ... }    // ni null, ni vide
```

L'ordre compte : `||` s'arrête dès que la première condition est vraie, donc `livres.Length` n'est pas lu si `livres` est null.
Dans l'autre sens (`livres.Length == 0 || livres == null`), ça **plante**.

Les recherches de l'APJ (`CGenUtil.Rechercher`) renvoient un tableau **vide**, jamais null, quand rien n'est trouvé.

### Accès au premier élément

```csharp
var premier = livres[0];                 // PLANTE si le tableau est vide
var premier2 = livres.FirstOrDefault();  // null si vide, sans planter
```

---

## 9. Comparer deux objets

```csharp
var a = new Livre { Id = "LIV001" };
var b = new Livre { Id = "LIV001" };

a == b            // FAUX : ce sont deux objets différents (comme en Java)
a.Id == b.Id      // VRAI : on compare ce qui compte
```

Pour savoir si deux objets représentent la même ligne de la base, **compare leurs identifiants**.

---

## 10. Les erreurs bêtes, en un tableau

| Erreur | Symptôme | Correction |
|---|---|---|
| `s.Length` / `s.Trim()` sur un null | `NullReferenceException` | `s?.Trim()` ou vérifier avant |
| `IsNullOrEmpty` pour un champ saisi | `"   "` accepté | `IsNullOrWhiteSpace` |
| `tableau[0]` sur un tableau vide | `IndexOutOfRangeException` | vérifier `Length > 0` ou `FirstOrDefault()` |
| `x.Length == 0 \|\| x == null` | plante | mettre le test `null` **en premier** |
| `double` pour « peut ne pas être renseigné » | 0 et « rien » confondus | `double?` |
| `DateTime.Now == date` | jamais vrai | comparer `.Date` |
| `obj1 == obj2` pour deux objets lus en base | toujours faux | comparer les `Id` |
| `!` pour faire taire un avertissement | plante plus tard | vérifier vraiment avec `if` |
| ignorer les soulignés jaunes | plantage en exécution | les lire : ils annoncent le bug |

---

## Aide-mémoire Java → C#

| Java | C# |
|---|---|
| `x == null` | `x == null` ou `x is null` |
| `x != null ? x.getA() : null` | `x?.A` |
| `x != null ? x : defaut` | `x ?? defaut` |
| `s.equals(t)` | `s == t` |
| `s.equalsIgnoreCase(t)` | `string.Equals(s, t, StringComparison.OrdinalIgnoreCase)` |
| `s == null \|\| s.isEmpty()` | `string.IsNullOrEmpty(s)` |
| `s == null \|\| s.trim().isEmpty()` | `string.IsNullOrWhiteSpace(s)` |
| `tableau.length == 0` | `tableau.Length == 0` |
| `liste.isEmpty()` | `liste.Count == 0` |
| `Integer x = null;` | `int? x = null;` |
