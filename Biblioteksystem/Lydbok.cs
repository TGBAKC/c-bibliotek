
using System;
namespace BibliotekSystem;



/// <summary>
/// Lydbok-klassen representerer en lydbok i biblioteket.
/// </summary>
public class Lydbok : Media

{
    
/// <summary>
/// Forfatter av lydboken.
/// </summary>
public string Forfatter { get; set; } ="";
/// <summary>
/// Varighet av lydboken.
/// </summary>
public  TimeSpan Varighet { get; set; }




/// <summary>
/// Konstruktør for Lydbok-klassen. 
/// </summary>

public Lydbok(string tittel, string forfatter, int publiseringsår,  TimeSpan varighet)
    : base(tittel, publiseringsår, 7)
    {
        Forfatter = forfatter;
        Varighet = varighet;
    }
/// <summary>
/// Viser informasjon om Lydboken.
/// </summary>
    public override void VisInfo()
{
    Console.WriteLine($"[{MediaID}] Lydbok: '{Tittel}' av {Forfatter} - {Varighet}");
}

    
}