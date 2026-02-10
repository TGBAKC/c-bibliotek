
using System;
namespace BibliotekSystem;


public abstract class Media
{
   

public string Tittel {get; set;} = "";
public string MediaID {get; } = Guid.NewGuid().ToString();
public int Publiseringsår{get; set;} 

public bool ErUtlånt{get; set;} 

public int LånePeriodeDager{get; private set;}



 protected Media(string tittel , int publiseringsår,int lånePeriodeDager )
    {
        if (string.IsNullOrWhiteSpace(tittel))
        {
            throw new ArgumentException("Tittel kan ikke være tom eller bare mellomrom.", nameof(tittel));
        }
        if (publiseringsår < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(publiseringsår), "Publiseringsår kan ikke være negativt.");
        }
        if (lånePeriodeDager <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lånePeriodeDager), "Låneperiode må være større enn 0 dager.");
        }
    
        
        Tittel = tittel;
        Publiseringsår = publiseringsår;
        LånePeriodeDager = lånePeriodeDager;
        ErUtlånt = false;
      
    }

    
public abstract void VisInfo();

}