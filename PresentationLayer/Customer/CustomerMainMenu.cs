namespace PresentationLayer.Customer
{
    public class CustomerMainMenu : IMenu
    {
        public void ShowMenu(MenuContext context)
        {
            bool choice = false;
            Console.Clear();
            Console.WriteLine("- Huvudmeny -");
            Console.WriteLine("1. Hyra fordon");
            Console.WriteLine("2. Visa personuppgifter");
            Console.WriteLine("3. Visa åkhistorik");
            int validChoice = context.validationController.GetInput(0);

            while (choice == false)
            {
                switch (validChoice)
                {
                    case 1:
                        // Hyra fordon (detaljer måste implementeras)
                        Console.WriteLine("Hyra fordon visas här.");
                        choice = true;
                        break;

                    case 2:
                        // Visa personuppgifter (detaljer måste implementeras)
                        Console.Clear();
                        Console.WriteLine("- Dina personuppgifter -");
                        choice = true;
                        break;

                    case 3:
                        // Visa åkhistorik (detaljer måste implementeras)
                        Console.WriteLine("Åkhistorik visas här.");
                        choice = true;
                        break;

                    default:
                        Console.WriteLine("Fel val. Försök igen.");
                        validChoice = context.validationController.GetInput(0);
                        break;
                }
            }
        }
    }
}
