

using System;
using System.Collections.Generic;
using System.Linq;
using BibliotekSystem;



/// Bibliotek-klassen fungerer som hovedkontrolleren for bibliotekssystemet. Den håndterer registrering av brukere, administrasjon av medieutlån og innlevering, samt visning av tilgjengelige medier og brukerens aktive utlån. Klassen sikrer at kun ansatte kan legge til media, og at brukere ikke kan låne mer enn det tillatte antallet medier samtidig. Den opprettholder også en historikk over alle utlån for å kunne spore hvilke medier som er lånt ut og når de forventes å bli levert tilbake.

public class Bibliotek
{

/// <summary>
/// Register over alle medier i biblioteket.
/// </summary>

 public List<Media> MedieRegister{get;} = new();

 /// <summary>
 /// Register over alle brukere i biblioteket.
 /// </summary>
public List<Bruker>BrukerRegister{get;} = new();
/// <summary>
/// Register over alle utlån i biblioteket.
/// </summary>
public List<Utlån> UtlånsHistorikk{get;} = new();


/// <summary>
/// Legger til et nytt medie i biblioteket.Kun ansatte kan lege til.
/// </summary>
public void LeggTilMedia(Media media ,Bruker bruker)
    {
        if(bruker is not   Ansatt)
        {
            Console.WriteLine("Kun ansatte kan legge til media.");
            return;
        }
        
        
            MedieRegister.Add(media);
            Console.WriteLine("Media lagt til.");
        
    }
    
/// <summary>
/// Registrer en ny bruker i biblioteket.Skjekker null.
/// </summary>

   public void RegistrerBruker(Bruker bruker)
    {
         if (bruker == null)
        {
            Console.WriteLine("Ugyldig bruker. Kan ikke registrere null.");
            return;
        }
        if (BrukerRegister.Any(b => b.BrukerID == bruker.BrukerID))
        {
            Console.WriteLine("Bruker med samme ID er allerede registrert.");
            return;
        }
       

        BrukerRegister.Add(bruker);
        Console.WriteLine("Bruker registrert.");
    }


/// <summary>
/// Håndterer utlån av media til en bruker. Sjekker at media og bruker eksisterer, at brukeren kan låne, og at media ikke allerede er utlånt.
/// </summary>
public void LånMedia(string mediaID, string brukerID)
    {
      if(!MedieRegister.Any(m =>m.MediaID == mediaID))

        {
            Console.WriteLine("Media ikke funnet.");
            return;
        }
      if(!BrukerRegister.Any(b=> b.BrukerID == brukerID))
        {
            Console.WriteLine("Bruker ikke funnet.");
            return;
        }

      
     Media?media = MedieRegister.FirstOrDefault(m => m.MediaID == mediaID);
    
    if(media==null)
        {
            Console.WriteLine("Media ikke funnet.");
            return;
        }
      Bruker?bruker = BrukerRegister.FirstOrDefault(b => b.BrukerID == brukerID);

      if(bruker == null)
        {
            Console.WriteLine("Bruker ikke funnet.");
            return;
        }
        if(!bruker.KanLåne())
        {
            Console.WriteLine("Brukeren har nådd maks utlån.");
            return;
        }
     if(media.ErUtlånt)
        {
            Console.WriteLine("Media er allerede utlånt.");
            return;
        }
         media.MarkerSomUtlånt();
         Utlån utlån = new Utlån(media,bruker );
         UtlånsHistorikk.Add(utlån);
         bruker.UtlånteMedier.Add(media);
         Console.WriteLine($"✓ '{media.Tittel}' ble lånt til {bruker.Navn}");
Console.WriteLine($"Forfallsdato: {utlån.ForventetInnleveringsDato:d}");

        }


    /// <summary>
    /// Håndterer innlevering av media. Sjekker at det finnes et aktivt utlån for den gitte media og bruker, og markerer media som levert.
    /// </summary>
   
public void LeverInnMedia(string mediaID, string brukerID)
    {
 
 
    Utlån? utlån = UtlånsHistorikk.FirstOrDefault(u=> u.Media.MediaID == mediaID && u.Bruker.BrukerID == brukerID && u.InnlevertDato == null);  
   



    
     if(utlån == null)
        {
      Console.WriteLine("Utlån ikke funnet for denne media og bruker.");
      return;
        }
    utlån.InnlevertDato = DateTime.Now;

       

   utlån.Media.MarkerSomLevert();
   utlån.Bruker.UtlånteMedier.Remove(utlån.Media);
   Console.WriteLine("Media levert inn.");


        }
    
    


/// <summary>
/// Viser alle tilgjenegelige medier i biblioteket.
/// </summary>
public void VisTilgjengeligeMedier()
    {
  if(!MedieRegister.Any(m => !m.ErUtlånt))
        {
            Console.WriteLine("ingen tilgjengelige medier .");
            return;
             



    }

foreach(var m in MedieRegister.Where(m => !m.ErUtlånt))
{
    m.VisInfo();
}

           }

     /// <summary>
     /// Viser alle aktive utlån for en gitt bruker.   
     /// </summary>
   
public void VisMineUtlån(string brukerID)
    {
        

  if (!BrukerRegister.Any(b => b.BrukerID == brukerID))
        {
            Console.WriteLine("Bruker ikke funnet.");
            return;
        }
if( !UtlånsHistorikk.Any(u => u.Bruker.BrukerID == brukerID && u.InnlevertDato == null)) 

        {
            Console.WriteLine("Ingen aktive utlån for denne brukeren.");
            return;
        }
    foreach(var utlån in UtlånsHistorikk.Where(u => u.Bruker.BrukerID == brukerID && u.InnlevertDato == null))

    {
      utlån.Media.VisInfo();
      Console.WriteLine($"forfalsdato: {utlån.ForventetInnleveringsDato:d}");

     

    }}}