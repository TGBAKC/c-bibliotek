









public class Ansatt : Bruker
{
    



/// <summary>
///  Ansatte kan lane opptil 10 medier samtidig, og har ingen begrensning på utlånsperioden. De kan også legge til nye medier i biblioteket, og registrere nye brukere. Ansatte har tilgang til alle funksjoner i bibliotekssystemet, inkludert administrasjon av medier og brukere.
/// </summary>

public Ansatt(string navn, string epost):
base (navn, epost)
    {
        
    }



/// <summary>
/// sjekker om en ansatt kan lane flere medier .
/// </summary>


public override  bool  KanLåne()
     {

       return UtlånteMedier.Count < 10;


    }


}