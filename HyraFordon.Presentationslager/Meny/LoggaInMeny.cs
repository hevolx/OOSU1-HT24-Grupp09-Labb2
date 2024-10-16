using HyraFordon.Presentationslager.Kund;

namespace HyraFordon.Presentationslager.Meny
{
    /// <summary>
    /// Ska be användaren att skriva in namn och lösenord
    /// </summary>
    public class LoggaInMeny : IMeny
    {
        public void VisaMeny(MenyKontext kontext)
        {
            while (kontext.session == null)
            {
                Console.Clear();
                Console.WriteLine("- Inloggning -");
                string mejlAdress = kontext.valideringKontroller.HämtaInmatning("Mejladress: ");
                string lösenOrd = kontext.valideringKontroller.HämtaInmatning("Lösenord: ");

                kontext.session = kontext.användareKontroller.LoggaIn(mejlAdress, lösenOrd);


                if (kontext.session != null)
                {
                    // Skapa en instans av HuvudMeny och visa den
                    HuvudMenyKund huvudMeny = new HuvudMenyKund();
                    huvudMeny.VisaMeny(kontext);  // Anropa huvudmenyn
                }
                else
                {
                    Console.WriteLine("\nFelaktigt mejladress eller lösenord. Klicka <Enter> för att försöka på nytt...");
                    Console.ReadKey();
                }
            }

        }

    }
}