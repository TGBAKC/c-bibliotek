









public class Ansatt : Bruker
{
    




public Ansatt(string navn, string epost):
base (navn, epost)
    {
        
    }





public override  bool  KanLåne()
     {

       return UtlånteMedier.Count < 10;


    }


}