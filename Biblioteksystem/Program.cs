using BibliotekSystem;

class Program
{
    static void Main()
    {
        Bibliotek bibliotek = new Bibliotek();

        Ansatt ansatt = new Ansatt("Admin", "admin@bibliotek.no");
        bibliotek.RegistrerBruker(ansatt);
Medlem bruker = new Medlem("Ola Nordmann", "ola@eksempel.no");
bibliotek.RegistrerBruker(bruker);


        bibliotek.RegistrerBruker(bruker);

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

            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    bibliotek.VisTilgjengeligeMedier();
                    break;

                case "2":
                    Console.Write("Skriv inn MediaID: ");
                    string mediaID = Console.ReadLine();
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerID = Console.ReadLine();
                    bibliotek.LånMedia(mediaID, brukerID);
                    break;

                case "3":
                    Console.Write("Skriv inn MediaID: ");
                    string mediaIDInn = Console.ReadLine();
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIDInn = Console.ReadLine();
                    bibliotek.LeverInnMedia(mediaIDInn, brukerIDInn);
                    break;

                case "4":
                    Console.Write("Skriv inn BrukerID: ");
                    string brukerIDUtlån = Console.ReadLine();
                    bibliotek.VisMineUtlån(brukerIDUtlån);
                    break;

                case "5":
                    Console.Write("Tittel: ");
                    string tittel = Console.ReadLine();

                    Console.Write("Forfatter: ");
                    string forfatter = Console.ReadLine();

                    Console.Write("Publiseringsår: ");
                  if(!int.TryParse(Console.ReadLine(), out int år)  || år < 1800 || år > DateTime.Now.Year)
                    {
                        Console.WriteLine("Ugyldig år. Må være et heltall.");
                        break;
                    }

                    Console.Write("Antall sider: ");
                    int sider = int.Parse(Console.ReadLine());

                    Media bok = new Bok(tittel, forfatter, år, sider);
                    bibliotek.LeggTilMedia(bok, ansatt);
                    break;

                case "6":
                    Console.Write("Navn: ");
                    string navn = Console.ReadLine();
                    Console.Write("Epost: ");
                    string epost = Console.ReadLine();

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
