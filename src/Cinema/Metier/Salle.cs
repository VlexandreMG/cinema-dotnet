namespace Cinema.metier;

using Apj.Bean;
using Apj.Utils;

public class Salle : ClassMapTable {
    public string id {get;set}
    public string nom {get;set}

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
