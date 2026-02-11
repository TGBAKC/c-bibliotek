
using System;
namespace BibliotekSystem;







/// <summary>
/// Tidsskrift-klassen representerer et tidsskrift i biblioteket.
/// </summary>

public class Tidsskrift: Media
{
   public int Utgavenummer {get; set;} 
   public string Måned {get; set;}= "";



/// <summary>
/// Tidsskrifter har en standard laneperieode på 3 dager.
/// </summary>

public Tidsskrift (string tittel, int publiseringsår , int utgavenummer ,string måned )
 :base (tittel,publiseringsår ,3 )

    {
        
 Utgavenummer = utgavenummer;
 Måned = måned ;

    }


/// <summary>
/// Viser informasjon om tidsskriftet.
/// </summary>
  public override void VisInfo()
{
    Console.WriteLine($"[{MediaID}] Tidsskrift: '{Tittel}' - Utgave {Utgavenummer}, {Måned} {Publiseringsår}");
}


}