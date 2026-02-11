



/// <summary>
/// Medlem-klassen representerer en vanlig bruker av biblioteket.
/// </summary>

public class Medlem : Bruker
{



/// <summary>
/// Medlemmer kan lane opptil5 medier.
/// </summary>

public Medlem (string navn ,string epost):
base (navn,epost)
    {
        

    }

/// <summary>
/// sjekker ome t medlem kan lane flere medier.
/// </summary>
public override bool KanLåne()
     {
        return UtlånteMedier.Count < 5;
     }
    
    
    }







