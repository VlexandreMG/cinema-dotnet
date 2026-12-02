namespace Cinema.metier;

using Apj.Bean;
using Apj.Utils;

public class Salle : ClassMAPTable {
    public string? id {get;set;}
    public string? nom {get;set;}

    public Salle() {
        SetNomTable("SALLE"); 
    }

    // ═══ LA CLE PRIMAIRE ═══
    public override void ConstruirePK(Connexion c)
    {
        PreparePk("SALLE", "GETSEQSALLE");     // -> LIV000001, LIV000002...
        id = MakePK(c);
    }

    public override string? GetTuppleID() => id;
    public override string GetAttributIDName() => "id";
}
