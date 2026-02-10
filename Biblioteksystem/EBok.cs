

using System;
namespace BibliotekSystem;



public class EBok : Media
{
    

public string Forfatter {get; set;} = "";
public double Filstørrelse {get; set;}

 public EBok( string tittel,string forfatter,int Publiseringsår, double filstørrelse)
  : base (tittel,Publiseringsår ,21)

    {
        
 Forfatter = forfatter ;
 ;




    }

    public override void VisInfo()
    {
    Console.WriteLine($"[EBok] {Tittel} ({Publiseringsår}) - {Forfatter}, {Filstørrelse} MB");
    }


}