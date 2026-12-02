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
        PreparePk("SALLE", "GETSEQSALLE");     // -> LIV000001, LIV000002...
        Id = MakePK(c);
    }

    public override string? GetTuppleID() => Id;
    public override string GetAttributIDName() => "id";
}
