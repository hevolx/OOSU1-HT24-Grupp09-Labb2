namespace BusinessLayer
{
    public class ValidationController
    {
        public string GetInput(string textFieldLetter)
        {
            Console.Write(textFieldLetter);
            string input = Console.ReadLine();

            // Kontrollera om inmatningen är tom eller innehåller endast vita tecken
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Fältet får inte vara tomt. Försök igen.");
                Console.Write(textFieldLetter);
                input = Console.ReadLine();
            }

            return input; // Returnera det giltiga inmatade värdet
        }

        public int GetInput(int number)
        {
            Console.Write(": ");
            string input = Console.ReadLine();
            int digit;

            // Kontrollera om inmatningen är ett giltigt heltal
            while (int.TryParse(input, out digit) == false)
            {
                Console.WriteLine("Fältet måste innehålla ett giltigt heltal. Försök igen.");
                Console.Write(": ");
                input = Console.ReadLine();
            }
            return digit; // Returnera det giltiga heltalsvärdet
        }
    }
}
