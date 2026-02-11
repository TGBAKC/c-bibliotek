



namespace BibliotekSystem;

using System;


public class Utlån
{
  /// <summary>
  /// unik ID for hvert utlån.
  /// </summary>
   
public string UtlånsID {get;} = Guid.NewGuid().ToString();
/// <summary>
/// Mediet som er lånt ut.
/// </summary>
public Media Media {get;}
/// <summary>
/// Brukeren som har lånt mediet.
/// </summary>
public Bruker Bruker {get;}
/// <summary>
/// Datoen da mediet ble lånt ut.
/// </summary>
public DateTime UtlånsDato {get;}
/// <summary>
/// Forventet innleveringsdato basert på utlånsdato og mediets låneperiode. Denne datoen beregnes automatisk når et nytt utlån opprettes, og den brukes til å sjekke om et utlån er forsinket eller ikke.
/// </summary>
public DateTime ForventetInnleveringsDato {get;} 
/// <summary>
/// Datoen da mediet faktisk ble levert inn. 
/// </summary>
 public DateTime? InnlevertDato {get; set;} = null;

/// <summary>
/// skaper et nytt utlan.
/// </summary>

public Utlån(Media media,Bruker bruker )

    {
        Media = media ?? throw new ArgumentNullException(nameof(media));
        Bruker= bruker ?? throw new ArgumentNullException(nameof(bruker));

        UtlånsDato = DateTime.Now;
  ForventetInnleveringsDato = UtlånsDato.AddDays(media.LånePeriodeDager);
    }


/// <summary>
/// sjekekr om utlånet er forsinket .
/// </summary>

 public  bool ErForsinket()
    {
        if (InnlevertDato == null)
        {
            return DateTime.Now > ForventetInnleveringsDato;
        }
        else
        {
            return InnlevertDato.Value >  ForventetInnleveringsDato;
        }
    }

}