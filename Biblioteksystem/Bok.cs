
using System;
namespace BibliotekSystem;


/// <summary>
/// Bok-klassen representerer en fysisk bok i biblioteket.
/// </summary>

public class Bok : Media

{
 /// <summary>   
 /// /// Forfatter av boken.
public string Forfatter {get; set;} ="";
/// <summary>
/// Antall sider i boken.
/// </summary>
public int AntallSider {get;set;}

 public Bok( string tittel,string forfatter,int publiseringsår, int antallSider)
  : base (tittel,publiseringsår ,14)
 {


Forfatter  = forfatter;
AntallSider = antallSider;

 

 }

/// <summary>
/// Viser in formasjon om boken.
/// </summary>
    public override void VisInfo()
    {
       Console.WriteLine($"[{MediaID}] Bok:  '{Tittel}' av {Forfatter} ({Publiseringsår}) -  {AntallSider} sider");
    }


}