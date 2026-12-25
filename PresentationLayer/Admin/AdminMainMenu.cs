namespace PresentationLayer.Admin
{
    public class AdminMainMenu : IMenu
    {
        public void ShowMenu(MenuContext context)
        {
            bool choice = false;
            Console.Clear();
            Console.WriteLine("- Huvudmeny admin -");
            Console.WriteLine("1. Lägga till fordon");
            Console.WriteLine("2. Uppdatera fordon");
            Console.WriteLine("3. Ta bort fordon");
            int validChoice = context.validationController.GetInput(0);

            while (!choice)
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
                        Console.WriteLine("Visa personuppgifter.");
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
