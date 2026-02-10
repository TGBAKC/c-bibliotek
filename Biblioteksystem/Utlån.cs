





using BibliotekSystem;

public class Utlån
{
    
public string UtlånsID {get;} = Guid.NewGuid().ToString();
public Media Media {get;}
public Bruker Bruker {get;}

public DateTime UtlånsDato {get;}
public DateTime ForventetInnleveringsDato {get;} 
 public DateTime? InnlevertDato {get; set;} = null;


public Utlån(Media media,Bruker bruker )

    {
        Media = media ?? throw new ArgumentNullException(nameof(media));
        Bruker= bruker ?? throw new ArgumentNullException(nameof(bruker));

        UtlånsDato = DateTime.Now;
  ForventetInnleveringsDato = UtlånsDato.AddDays(media.LånePeriodeDager);
    }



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