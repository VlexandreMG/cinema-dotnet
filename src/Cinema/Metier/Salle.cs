using Apj.Bean;
using Apj.Utils;

namespace Cinema.Metier;

public class Salle : ClassMAPTable {
    public string? Id {get;set;}
    public string? Nom {get;set;}

    public Salle() {
        SetNomTable("SALLE"); 
    }

    // ═══ LA CLE PRIMAIRE ═══
    public override void ConstruirePK(Connexion c)
    {
        PreparePk("SAL", "GETSEQSALLE");     // -> LIV000001, LIV000002...
        Id = MakePK(c);
    }

    public override string? GetTuppleID() => Id;
    public override string GetAttributIDName() => "id";

    public static Salle[] GetAll() {
        using var c = new UtilDB().GetConn();
        try
        {
            Object[] res = CGenUtil.Rechercher(new Salle(), null, null, c, " order by nom asc");
            return (Salle[]) res;
            // ... ton travail, en passant c partout ...
        }
        catch
        {
            throw;          // relance l'erreur (Java : throw e;)
        }
    }

    public override ClassMAPTable CreateObject(string u, Connexion c)              // C#
    {
        Nom = Nom?.Trim();
        if (string.IsNullOrEmpty(Nom))
        {
            throw new Exception("La salle n'a pas de nom. S'il vous plaît, mettez un nom.");
        }
        return base.CreateObject(u, c);
    }

}
