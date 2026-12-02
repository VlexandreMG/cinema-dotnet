# Squelette d'une classe métier

Un modèle à copier pour chaque nouvelle classe, puis à remplir.
Les mots en `MAJUSCULES_ENTRE_CHEVRONS` sont à remplacer.

---

## 1. Avant de copier : les réponses à avoir

| Question | Où trouver | Exemple (Livre) |
|---|---|---|
| Nom de la table ? | la base | `LIVRE` |
| Ses colonnes et leur type ? | la base | `ID` texte, `TITRE` texte, `PRIX` nombre |
| Préfixe des identifiants ? | les identifiants existants / ta convention | `LIV` |
| Fonction de séquence ? | la base (`GETSEQ...`) | `GETSEQLIVRE` |
| Classe parente ? | voir section 3 | `ClassMAPTable` |
| Règles ? | ta réflexion : phrase + cas | « le prix doit être positif » |

Si une case est vide, ne commence pas à coder : va chercher la réponse.

---

## 2. Le squelette

Fichier : `src/Cinema/Metier/<NOM_CLASSE>.cs`

```csharp
using Apj.Bean;
using Apj.Utils;

namespace Cinema.Metier;

/// <summary><CE_QUE_REPRESENTE_LA_CLASSE>. Table <NOM_TABLE>.</summary>
public class <NOM_CLASSE> : ClassMAPTable
{
    // ═══ 1. LES COLONNES ═══
    // une propriété par colonne, même nom que la colonne (majuscule au début)
    public string? Id { get; set; }
    public string? <COLONNE_TEXTE> { get; set; }
    public double <COLONNE_NOMBRE> { get; set; }
    public DateTime? <COLONNE_DATE> { get; set; }

    // ═══ 2. LA TABLE ═══
    public <NOM_CLASSE>()
    {
        SetNomTable("<NOM_TABLE>");
    }

    // ═══ 3. LA CLÉ PRIMAIRE ═══
    public override void ConstruirePK(Connexion c)
    {
        PreparePk("<PREFIXE>", "<FONCTION_SEQUENCE>");     // -> <PREFIXE>000001, <PREFIXE>000002...
        Id = MakePK(c);
    }

    public override string? GetTuppleID() => Id;
    public override string GetAttributIDName() => "id";

    // ═══ 4. LES RÈGLES (à la création) ═══
    public override ClassMAPTable CreateObject(string u, Connexion c)
    {
        // a) nettoyer les valeurs saisies
        // b) vérifier chaque règle : throw new Exception("message clair") si elle n'est pas respectée
        return base.CreateObject(u, c);     // c) enregistrer : TOUJOURS en dernier
    }

    // ═══ 5. LES FONCTIONS UTILES (lecture, calculs) ═══
    public static <NOM_CLASSE>[] GetAll()
    {
        using var c = new UtilDB().GetConn();
        return (<NOM_CLASSE>[])CGenUtil.Rechercher(new <NOM_CLASSE>(), null, null, c, " order by <COLONNE>");
    }
}
```

### Ce que chaque partie fait

| Partie | Obligatoire ? | Rôle |
|---|---|---|
| 1. Colonnes | oui | l'APJ fabrique le SQL à partir d'elles |
| 2. Constructeur | oui | dire quelle table lire et écrire |
| 3. Clé primaire | oui (`GetTuppleID`, `GetAttributIDName`) ; `ConstruirePK` si l'id vient d'une séquence | fabriquer et donner l'identifiant |
| 4. Règles | non, mais presque toujours utile | refuser les données invalides avant l'insertion |
| 5. Fonctions | non | ce dont les pages auront besoin |

**Toujours dans cet ordre** : colonnes → table → clé → règles → fonctions.
Quand toutes tes classes suivent le même plan, tu retrouves tout de suite ce que tu cherches.

---

## 3. Quelle classe parente choisir ?

| La table… | Parent | Exemple |
|---|---|---|
| est une simple donnée (pas de visa, pas de lignes) | `ClassMAPTable` | `Salle`, `TypePlace` |
| a une colonne `ETAT` (créé, validé, annulé) | `ClassEtat` | un achat qu'on valide |
| a des lignes dans une autre table | `ClassMere` | `Reservation` |
| est une ligne d'une autre table | `ClassFille` | `ReservationDetail` |

`ClassMere` et `ClassFille` ajoutent quelques lignes dans le constructeur. On les verra le moment venu.

---

## 4. Choisir le type d'une colonne

| Colonne Oracle | Type C# | Remarque |
|---|---|---|
| `VARCHAR2`, `CHAR` | `string?` | toujours avec `?` |
| `NUMBER` sans décimales (quantité, état) | `int` | |
| `NUMBER` avec décimales (prix, montant) | `double` | |
| `DATE` | `DateTime?` | |
| un nombre qui peut ne pas être renseigné | `int?` / `double?` | sinon « rien » et 0 se confondent |
| un identifiant (`ID`, `IDSALLE`...) | `string?` | même s'il ne contient que des chiffres : c'est du texte en base |

---

## 5. Liste de contrôle avant de dire « fini »

- [ ] Le nom du fichier = le nom de la classe.
- [ ] Chaque colonne de la table a sa propriété, avec le bon type.
- [ ] `SetNomTable` a le bon nom de table.
- [ ] Le préfixe suit la convention des autres classes.
- [ ] La fonction de séquence **existe vraiment** dans Oracle (le compilateur ne le vérifie pas !).
- [ ] Les commentaires disent la vérité (pas de `LIV000001` copié dans une autre classe).
- [ ] Chaque règle a été écrite en français avec ses cas **avant** le code.
- [ ] `base.CreateObject(u, c)` est bien appelé, et en dernier.
- [ ] `dotnet build` : 0 erreur, 0 avertissement.
- [ ] Testé : la lecture (`GetAll`), une création valide, chaque cas refusé. Les données de test sont supprimées.
