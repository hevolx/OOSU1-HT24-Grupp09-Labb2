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

            kontext.session = kontext.användareKontroller.LoggaIn(mejlAdress, lösenOrd);

            // Skapa en instans av HuvudMeny och visa den
            HuvudMeny huvudMeny = new HuvudMeny();
            huvudMeny.VisaMeny(kontext);  // Anropa huvudmenyn

        }

    }
}