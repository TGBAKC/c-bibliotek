



using BibliotekSystem;






public abstract class Bruker {
    

public string BrukerID { get;} = Guid.NewGuid().ToString();
public string Navn {get; private set;}
public string Epost {get; private set;}
 public List<Media> UtlånteMedier{get;} = new();


public Bruker (string navn, string epost)
    {


      if(string.IsNullOrWhiteSpace(navn))
    
      throw new ArgumentException("Navn kan ikke være tomt eller bare mellomrom.", nameof(navn));
    
      if(string.IsNullOrWhiteSpace(epost) || !epost.Contains("@"))
      
      throw new ArgumentException("Epost kan ikke være tomt eller bare mellomrom.", nameof(epost));
      Navn = navn;
      Epost =epost;


    }

public abstract bool KanLåne();
 
}




