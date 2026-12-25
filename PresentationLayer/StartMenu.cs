using PresentationLayer.Main;

namespace PresentationLayer
{
    public class StartMenu : IMenu
    {
        public void ShowMenu(MenuContext context)
        {
            bool choice = false;
            Console.WriteLine("1. Logga in");
            Console.WriteLine("2. Skapa konto");
            int validChoice = int.Parse(Console.ReadLine());

            while (!choice)
            {
                switch (validChoice)
                {
                    case 1:
                        LoginMenu loginMenu = new LoginMenu();
                        loginMenu.ShowMenu(context);
                        choice = true;
                        break;
                    case 2:
                        CreateAccountMenu createAccountMenu = new CreateAccountMenu();
                        createAccountMenu.ShowMenu(context);
                        // TODO : Skapa konto
                        choice = true;
                        break;
                    default:
                        Console.WriteLine("Fel val");
                        break;

                }
            }
        }
    }
}
