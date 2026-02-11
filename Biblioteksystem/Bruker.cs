using BibliotekSystem;

using System;


public abstract class Bruker {
    
/// <summary>
/// Bruker-klassen representerer en person som kan låne medier fra biblioteket. Hver bruker har et unikt ID, navn, epostadresse og en liste over medier de har lånt. Brukere kan være enten vanlige brukere eller ansatte, og de har forskjellige rettigheter når det gjelder hvor mange medier de kan låne samtidig og hvor lenge de kan ha dem utlånt. Brukere kan også se hvilke medier de har lånt og når de forventes å levere dem tilbake.
/// </summary>
public string BrukerID { get;} = Guid.NewGuid().ToString();
/// <summary>
/// Navn på brukeren.
/// </summary>
public string Navn {get; private set;}
/// <summary>
/// Epostadresse til brukeren.
/// </summary>
public string Epost {get; private set;}
/// <summary>
/// Liste over medier som bruekeren har lånt.
/// </summary>
 public List<Media> UtlånteMedier{get;} = new();

/// <summary>
/// Konstruktør for Bruker-klassen. 
/// </summary>

public Bruker (string navn, string epost)
    {


      if(string.IsNullOrWhiteSpace(navn))
    
      throw new ArgumentException("Navn kan ikke være tomt eller bare mellomrom.", nameof(navn));
    
      if(string.IsNullOrWhiteSpace(epost) || !epost.Contains("@"))
      
      throw new ArgumentException("Epost kan ikke være tomt eller bare mellomrom.", nameof(epost));
      Navn = navn;
      Epost =epost;


    }
/// <summary>
/// Sjekker om brukeren kan låne flere medier.
/// </summary>

public abstract bool KanLåne();
 
}




