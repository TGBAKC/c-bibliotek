
using System;
using System.Runtime.InteropServices.Marshalling;

namespace BibliotekSystem;

class Program
{
    static void Main()
    {
        Bibliotek bibliotek = new Bibliotek();

        Ansatt ansatt = new Ansatt("Admin", "admin@bibliotek.no");
        bibliotek.RegistrerBruker(ansatt);
Medlem bruker = new Medlem("Ola Nordmann", "ola@eksempel.no");
bibliotek.RegistrerBruker(bruker);

///Legger til noen medier for testing.
bibliotek.LeggTilMedia(new Bok("1984", "George Orwell", 1949, 328), ansatt);
bibliotek.LeggTilMedia(new Lydbok("Sapiens", "Yuval Noah Harari", 2011, new TimeSpan(15, 17, 0)), ansatt);
bibliotek.LeggTilMedia(new EBok("Clean Code", "Robert C. Martin", 2008, 2.8), ansatt);
bibliotek.LeggTilMedia(new Tidsskrift("National Geographic", 2026, 3, "Mars"), ansatt);

Console.WriteLine($"Ansatt: {ansatt.Navn} - BrukerID: {ansatt.BrukerID}");
Console.WriteLine($"Medlem: {bruker.Navn} - BrukerID: {bruker.BrukerID}");
Console.WriteLine("Tips: Kopier BrukerID når du tester menyen.\n");


        while (true)
        {
            Console.WriteLine("\n=== Biblioteksystem ===");
            Console.WriteLine("1. Vis tilgjengelige medier");
            Console.WriteLine("2. Lån medie");
            Console.WriteLine("3. Lever inn medie");
            Console.WriteLine("4. Vis mine utlån");
            Console.WriteLine("5. Legg til nytt medie (kun ansatte)");
            Console.WriteLine("6. Registrer ny bruker");
            Console.WriteLine("0. Avslutt");
            Console.Write("Velg alternativ: ");

            string valg = Console.ReadLine()?? "" ;

            switch (valg)
            {
                case "1":
                    bibliotek.VisTilgjengeligeMedier();
                    break;

                case "2":
                    Console.Write("Skriv inn MediaID: ");
                    string mediaID = Console.ReadLine()?? "" ;
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerID = Console.ReadLine()?? "";
                    bibliotek.LånMedia(mediaID, brukerID);
                    break;

                case "3":
                    Console.Write("Skriv inn MediaID: ");
                    string mediaIDInn = Console.ReadLine() ?? "";
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIDInn = Console.ReadLine() ?? "";
                    bibliotek.LeverInnMedia(mediaIDInn, brukerIDInn);
                    break;

                case "4":
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIDUtlån = Console.ReadLine()?? "";
                    bibliotek.VisMineUtlån(brukerIDUtlån);
                    break;

                case "5":
           Console.Write("Skriv inn BrukerID (må være ansatt): ");
         string brukerIDLeggTil = Console.ReadLine() ?? "";

          Bruker? brukerLeggTil = bibliotek.BrukerRegister
         .FirstOrDefault(b => b.BrukerID == brukerIDLeggTil);

    if (brukerLeggTil is not Ansatt)
    {
        Console.WriteLine("Kun ansatte kan legge til media.");
        break;
    }
                    Console.Write("Tittel: ");
                    string tittel = Console.ReadLine() ?? "";

                    Console.Write("Forfatter: ");
                    string forfatter = Console.ReadLine() ?? "";

                    Console.Write("Publiseringsår: ");
                  if(!int.TryParse(Console.ReadLine(), out int år)  || år < 1800 || år > DateTime.Now.Year)
                    {
                        Console.WriteLine("Ugyldig år. Må være et heltall.");
                        break;
                    }

                    Console.Write("Antall sider: ");
                    
                    if(!int.TryParse(Console.ReadLine(), out int sider) || sider <= 0)
                    {
                        Console.WriteLine("Ugyldig antall sider. Må være et positivt heltall.");
                        break;
                    }
                    Media bok = new Bok(tittel, forfatter, år, sider);
                    bibliotek.LeggTilMedia(bok, brukerLeggTil);
                    break;

                case "6":
                    Console.Write("Navn: ");
                    string navn = Console.ReadLine() ?? "";
                    Console.Write("Epost: ");
                    string epost = Console.ReadLine() ?? "";

                    Medlem nyttMedlem = new Medlem(navn, epost);
                    bibliotek.RegistrerBruker(nyttMedlem);
                    break;

                case "0":
                    Console.WriteLine("Avslutter programmet.");
                    return;

                default:
                    Console.WriteLine("Ugyldig valg. Prøv igjen.");
                    break;
            }
        }
    }
}
