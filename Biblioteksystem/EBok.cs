

using System;
namespace BibliotekSystem;


/// <summary>
/// EBok-klassen representerer en elektronisk bok i biblioteket. 
/// </summary>
public class EBok : Media
{
    
/// <summary>
/// Forftatter av eboken.
/// </summary>
public string Forfatter {get; set;} = "";
/// <summary>
/// Filstørrelse i megabyte (MB) for eboken.
/// </summary>
public double Filstørrelse {get; set;}
/// <summary>
/// eBoker har en standard låneperiode på 21 dager, og kan ikke fornyes. De kan lånes av både vanlige brukere og ansatte
/// </summary>

 public EBok( string tittel,string forfatter,int publiseringsår, double filstørrelse)
  : base (tittel,publiseringsår ,21)

    {
        
 Forfatter = forfatter ;
   Filstørrelse = filstørrelse ;





    }
/// <summary>
/// Viser informasjon om eboken.
/// </summary>
    public override void VisInfo()
{
    Console.WriteLine($"[{MediaID}] E-bok: '{Tittel}' av {Forfatter} - {Filstørrelse} MB");
}


}