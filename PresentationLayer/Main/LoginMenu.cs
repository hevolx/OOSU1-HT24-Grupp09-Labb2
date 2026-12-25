using PresentationLayer.Customer;

namespace PresentationLayer.Main
{
    /// <summary>
    /// Ska be användaren att skriva in namn och lösenord
    /// </summary>
    public class LoginMenu : IMenu
    {
        public void ShowMenu(MenuContext context)
        {
            while (context.session == null)
            {
                Console.Clear();
                Console.WriteLine("- Inloggning -");
                string emailAddress = context.validationController.GetInput("Mejladress: ");
                string password = context.validationController.GetInput("Lösenord: ");

                context.session = context.userController.Login(emailAddress, password);


                if (context.session != null)
                {
                    // Skapa en instans av HuvudMeny och visa den
                    CustomerMainMenu mainMenu = new CustomerMainMenu();
                    mainMenu.ShowMenu(context);  // Anropa huvudmenyn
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