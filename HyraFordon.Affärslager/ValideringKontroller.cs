namespace HyraFordon.Affärslager
{
    public class ValideringKontroller
    {
        public string HämtaInmatning(string textFältBokstav)
        {
            Console.Write(textFältBokstav);
            string inmatning = Console.ReadLine();

            // Kontrollera om inmatningen är tom eller innehåller endast vita tecken
            while (string.IsNullOrWhiteSpace(inmatning))
            {
                Console.WriteLine("Fältet får inte vara tomt. Försök igen.");
                Console.Write(textFältBokstav);
                inmatning = Console.ReadLine();
            }

            return inmatning; // Returnera det giltiga inmatade värdet
        }
        public int HämtaInmatning(int nummer, string textFält)
        {
            Console.Write($"{textFält}");
            string inmatning = Console.ReadLine();
            int siffra;

            // Kontrollera om inmatningen är ett giltigt heltal
            while (!int.TryParse(inmatning, out siffra))
            {
                Console.WriteLine("Fältet måste innehålla ett giltigt heltal. Försök igen.");
                Console.Write(textFält);
                inmatning = Console.ReadLine();
            }
            return siffra; // Returnera det giltiga heltalsvärdet
        }
    }
}
