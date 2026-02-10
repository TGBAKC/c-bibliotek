


using BibliotekSystem;



public class Bibliotek
{

 public List<Media> MedieRegister{get;} = new();
public List<Bruker>BrukerRegister{get;} = new();
public List<Utlån> UtlånsHistorikk{get;} = new();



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
         media.ErUtlånt = true;
         Utlån utlån = new Utlån(media,bruker );
         UtlånsHistorikk.Add(utlån);
         bruker.UtlånteMedier.Add(media);
         Console.WriteLine("Media lånt ut.");

        }


    
public void LeverInnMedia(string mediaID, string brukerID)
    {
 
 
    Utlån? utlån = UtlånsHistorikk.FirstOrDefault(u=> u.Media.MediaID == mediaID && u.Bruker.BrukerID == brukerID && u.InnlevertDato == null);  
   



    
     if(utlån == null)
        {
      Console.WriteLine("Utlån ikke funnet for denne media og bruker.");
      return;
        }
    utlån.InnlevertDato = DateTime.Now;

       

   utlån.Media.ErUtlånt = false;
   utlån.Bruker.UtlånteMedier.Remove(utlån.Media);
   Console.WriteLine("Media levert inn.");


        }
    
    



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