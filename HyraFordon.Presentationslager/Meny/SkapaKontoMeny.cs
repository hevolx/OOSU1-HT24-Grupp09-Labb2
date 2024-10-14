using HyraFordon.Entiteter;
using HyraFordon.Presentationslager.Kund;

namespace HyraFordon.Presentationslager.Meny
{
    /// <summary>
    /// 1. Ska be användaren skriva in namn, ålder, mejladress, lösenord
    /// 2. Systemet kontrollerar om användaren är en admin eller kund
    /// </summary>
    public class SkapaKontoMeny : IMeny
    {
        public void VisaMeny(MenyKontext kontext)
        {
            while (kontext.session == null)
            {
                Console.Clear();
                Console.WriteLine("- Skapa konto -");
                string förNamn = kontext.valideringKontroller.HämtaInmatning("Förnamn: ");
                string efterNamn = kontext.valideringKontroller.HämtaInmatning("Efternamn: ");
                string mejlAdress = kontext.valideringKontroller.HämtaInmatning("Mejladress: ");
                string lösenOrd = kontext.valideringKontroller.HämtaInmatning("Lösenord: ");
                string accessNivå;
                if (lösenOrd == "admin")
                {
                    accessNivå = "Administratör";
                }
                else { accessNivå = "Kund"; }

                Person person = null;
                switch (accessNivå)
                {
                    case "Kund":
                        person = kontext.personKontroller.SkapaKund(förNamn, efterNamn, accessNivå);
                        break;
                    case "Administratör":
                        person = kontext.personKontroller.SkapaAdministratör(förNamn, efterNamn, accessNivå);
                        break;
                }


                Användare användare = kontext.användareKontroller.SkapaAnvändaren(person, mejlAdress, lösenOrd);


                // Uppdatera sessionen när en användare har skapats
                if (användare != null)
                {
                    kontext.session = new Session(användare);  // Skapa en ny session med den skapade användaren

                    // Visa nyskapad användare
                    //Console.WriteLine($"{användare.Person.Namn()}, {användare.MejlAdress} | {användare.Person.AccessNivå}");

                    // Skapa en instans av HuvudMeny och visa den
                    HuvudMenyKund huvudMeny = new HuvudMenyKund();
                    huvudMeny.VisaMeny(kontext);  // Anropa huvudmenyn
                }
                else
                {
                    Console.WriteLine("\nNågot gick fel. Klicka <Enter> för att försöka på nytt...");
                    Console.ReadKey();
                }
            }
        }
    }
}