using DataLayer;
using Entities;

namespace BusinessLayer
{
    public class UserController
    {
        // Egenskap
        private UserRepository userRepository = null;
        
        // Konstruktor
        public UserController()
        {
            userRepository = new UserRepository();
        }

        #region "Användare"
        /// <summary>
        /// Loggar in en användare baserat på mejladress och lösenord.
        /// </summary>
        /// <param name="emailAddress">Mejladressen för den användare som ska loggas in.</param>
        /// <param name="password">Lösenordet för att verifiera användaren.</param>
        /// <returns>En ny instans av Session om inloggningen lyckas; annars null</returns>
        public Session Login(string emailAddress, string password)
        {
            User user = userRepository.GetUser(emailAddress);

            if (user != null && user.VerifyPassword(password))
            {
                return new Session(user);
            }
            return null;
        }

        /// <summary>
        /// Hämtar en användare baserat på mejladress, via användarerepository.
        /// </summary>
        public User GetUser(string emailAddress)
        {
            return userRepository.GetUser(emailAddress);
        }
        #endregion

        #region "Skapa användare (kund eller administratör)"
        /// <summary>
        /// Skapar en ny kund genom att skicka parametrar till användarerepository.
        /// </summary>
        public User CreateCustomer(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {
            return userRepository.CreateCustomer(emailAddress, password, firstName, lastName, accessLevel);
        }

        /// <summary>
        /// Skapar en ny administratör genom att skicka parametrar till användarerepository.
        /// </summary>
        public User CreateAdministrator(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {
            return userRepository.CreateAdministrator(emailAddress, password, firstName, lastName, accessLevel);
        }
        #endregion
    }
}
