
using System;
namespace BibliotekSystem;




public class Lydbok : Media

{
    

public string Forfatter { get; set; } ="";
public  TimeSpan Varighet { get; set; }





public Lydbok(string tittel, string forfatter, int publiseringsår,  TimeSpan varighet)
    : base(tittel, publiseringsår, 7)
    {
        Forfatter = forfatter;
        Varighet = varighet;
    }

    public override void VisInfo()
    {
        Console.WriteLine($"[Lydbok] {Tittel} ({Publiseringsår}) - {Forfatter}, {Varighet} minutter");
    }
    
}