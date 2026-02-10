
using System;
namespace BibliotekSystem;









public class Tidsskrift: Media
{
   public int Utgavenummer {get; set;} 
   public string Måned {get; set;} 




public Tidsskrift (string tittel, int publiseringsår , int utgavenummer ,string måned ):base 
(tittel,publiseringsår ,3 )
    {
        
 Utgavenummer = utgavenummer;
 Måned = måned ;

    }



    public override void VisInfo()
    {
Console.WriteLine($"[Tidsskrift] {Tittel} ({Publiseringsår}) - Utgave {Utgavenummer}, {Måned}");
    }

}