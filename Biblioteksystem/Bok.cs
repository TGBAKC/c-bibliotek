
using System;
namespace BibliotekSystem;




public class Bok : Media

{
    
public string Forfatter {get; set;} ="";
public int AntallSider {get;set;}

 public Bok( string tittel,string forfatter,int Publiseringsår, int antallSider)
  : base (tittel,Publiseringsår ,14)
 {


Forfatter  = forfatter;
AntallSider = antallSider;

 

 }


    public override void VisInfo()
    {
       Console.WriteLine($"[Bok] {Tittel} ({Publiseringsår}) - {Forfatter}, {AntallSider} sider");
    }


}