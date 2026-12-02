using Apj.Bean;
using Apj.Utils;

namespace Cinema.Metier;

/// <summary><CE_QUE_REPRESENTE_LA_CLASSE>. Table <NOM_TABLE>.</summary>
public class TypePlace : ClassMAPTable
{
    // ═══ 1. LES COLONNES ═══
    // une propriété par colonne, même nom que la colonne (majuscule au début)
    public string? Id { get; set; }
    public string? Libelle { get; set; }
    public double Prix { get; set; }

    // ═══ 2. LA TABLE ═══
    public TypePlace()
    {
        SetNomTable("TYPEPLACE");
    }

    // ═══ 3. LA CLÉ PRIMAIRE ═══
    public override void ConstruirePK(Connexion c)
    {
        PreparePk("TPL", "GETSEQTYPEPLACE");     // -> <PREFIXE>000001, <PREFIXE>000002...
        Id = MakePK(c);
    }

    public override string? GetTuppleID() => Id;
    public override string GetAttributIDName() => "id";

    // ═══ 4. LES RÈGLES (à la création) ═══
    public override ClassMAPTable CreateObject(string u, Connexion c)
    {
        // a) nettoyer les valeurs saisies
        Libelle = Libelle.Trim();

        // b) vérifier chaque règle : throw new Exception("message clair") si elle n'est pas respectée
        if () {

        }

        if {
            
        }

        if {
            
        }

        if {
            
        }
        return base.CreateObject(u, c);     // c) enregistrer : TOUJOURS en dernier
    }

    // ═══ 5. LES FONCTIONS UTILES (lecture, calculs) ═══
    public static TypePlace[] GetAll()
    {
        using var c = new UtilDB().GetConn();
        return (TypePlace[])CGenUtil.Rechercher(new TypePlace(), null, null, c, " order by <COLONNE>");
    }
}
