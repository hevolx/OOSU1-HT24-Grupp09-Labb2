using Entities;
using PresentationLayer.Customer;

namespace PresentationLayer.Main
{
    /// <summary>
    /// 1. Ska be användaren skriva in namn, ålder, mejladress, lösenord
    /// 2. Systemet kontrollerar om användaren är en admin eller kund
    /// </summary>
    public class CreateAccountMenu : IMenu
    {
        public void ShowMenu(MenuContext context)
        {
            while (context.session == null)
            {
                Console.Clear();
                Console.WriteLine("- Skapa konto -");
                string firstName = context.validationController.GetInput("Förnamn: ");
                string lastName = context.validationController.GetInput("Efternamn: ");
                string emailAddress = context.validationController.GetInput("Mejladress: ");
                string password = context.validationController.GetInput("Lösenord: ");
                string accessLevel;
                if (password == "admin")
                {
                    accessLevel = "Administratör";
                }
                else { accessLevel = "Kund"; }

                Person person = null;
                switch (accessLevel)
                {
                    case "Kund":
                        person = context.personController.CreateCustomer(firstName, lastName, accessLevel);
                        break;
                    case "Administratör":
                        person = context.personController.CreateAdministrator(firstName, lastName, accessLevel);
                        break;
                }


                User user = context.userController.CreateUser(person, emailAddress, password);


                // Uppdatera sessionen när en användare har skapats
                if (user != null)
                {
                    context.session = new Session(user);  // Skapa en ny session med den skapade användaren

                    // Visa nyskapad användare
                    //Console.WriteLine($"{användare.Person.Namn()}, {användare.MejlAdress} | {användare.Person.AccessNivå}");

                    // Skapa en instans av HuvudMeny och visa den
                    CustomerMainMenu mainMenu = new CustomerMainMenu();
                    mainMenu.ShowMenu(context);  // Anropa huvudmenyn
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