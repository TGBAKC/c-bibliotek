namespace BibliotekSystem;

/// <summary>
/// er en abstrakt klasse.
/// </summary>
public abstract class Media
{
   
/// <summary>
/// Tittel på mediet.
/// </summary>
public string Tittel {get; set;} = "";
/// <summary>
/// 
/// </summary>

private static int teller = 1;
public string MediaID {get; }

/// <summary>
/// Publiseringsår for mediet.
/// </summary>
public int Publiseringsår{get; set;} 
/// <summary>
/// Indikerer om mediet er utlånt eller ikke.
/// </summary>
public bool ErUtlånt{get; private set;} 
/// <summary>
/// Låneperiode i dager for mediet.
/// </summary>
public int LånePeriodeDager{get; protected set;}



 protected Media(string tittel , int publiseringsår,int lånePeriodeDager )
    {
        if (string.IsNullOrWhiteSpace(tittel))
        {
            throw new ArgumentException("Tittel kan ikke være tom eller bare mellomrom.", nameof(tittel));
        }
        if (publiseringsår < 1800 || publiseringsår > 2026)
        {
            throw new ArgumentOutOfRangeException(nameof(publiseringsår), "Publiseringsår må være mellom 1800-2026.");
        }
        if(lånePeriodeDager <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lånePeriodeDager), "Låneperiode må være større enn 0.");
        }
    MediaID = $"M{teller:D3}";
        teller++;
        
        Tittel = tittel;
        Publiseringsår = publiseringsår;
        LånePeriodeDager = lånePeriodeDager;
        ErUtlånt = false;
      
    }
    /// <summary>
    /// Markerer mediet som utlånt.
    /// </summary>
     public void MarkerSomUtlånt() => ErUtlånt = true;
   
    /// <summary>
    /// Markerer mediet som levert tilbake.
    /// </summary>
    public void MarkerSomLevert()=> ErUtlånt = false;
  
    
       
    /// <summary>
    /// Viser informasjon om mediet. Denne metoden er abstrakt og må implementeres av alle konkrete medietyper (Bok, EBok, Lydbok, Tidsskrift).
    /// </summary>
public abstract void VisInfo();

}