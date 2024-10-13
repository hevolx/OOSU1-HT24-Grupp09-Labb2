namespace HyraFordon.Presentationslager.Meny
{
    /// <summary>
    /// Ska be användaren att skriva in namn och lösenord
    /// </summary>
    public class LoggaInMeny : IMeny
    {
        public void VisaMeny(MenyKontext kontext)
        {
            Console.Clear();
            Console.WriteLine("- Inloggning -");
            Console.Write("\nMejladress: ");
            string mejlAdress = Console.ReadLine();
            Console.Write("\nLösenord: ");
            string lösenOrd = Console.ReadLine();

            // Försök logga in användaren
            kontext.session = kontext.användareKontroller.LoggaIn(mejlAdress, lösenOrd);

            if (kontext.session != null)
            {
                // Inloggning lyckades, visa huvudmenyn
                HuvudMeny huvudMeny = new HuvudMeny();
                huvudMeny.VisaMeny(kontext);
            }
            else
            {
                // Inloggningen misslyckades
                Console.WriteLine("\nFelaktig mejladress eller lösenord. Försök igen.");
                Console.ReadKey();
                VisaMeny(kontext);  // Visa inloggningsmenyn igen
            }
        }
    }

}