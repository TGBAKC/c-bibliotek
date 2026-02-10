





public class Medlem : Bruker
{




public Medlem (string navn ,string epost):
base (navn,epost)
    {
        

    }


public override bool KanLåne()
     {
        return UtlånteMedier.Count < 5;
     }
    
    
    }







