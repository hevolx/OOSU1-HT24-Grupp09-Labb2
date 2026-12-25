using Entities;

namespace DataLayer
{
    public class UserRepository
    {
        private Database database;
        public UserRepository()
        {
            database = Database.Instance;
        }

        #region "Användare"
        /// <summary>
        /// Återger en användare från databasen baserat på mejladress.
        /// </summary>
        public User GetUser(string emailAddress)
        {
            return database.GetUser(emailAddress);
        }
        #endregion

        #region "Skapa användare (kund eller administratör)"
        /// <summary>
        /// Skapar en ny kund genom att skicka parametrar till databasen.
        /// </summary>
        public User CreateCustomer(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {
            return database.CreateCustomer(emailAddress, password, firstName, lastName, accessLevel);
        }

        /// <summary>
        /// Skapar en ny administratör genom att skicka parametrar till databasen.
        /// </summary>
        public User CreateAdministrator(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {
            return database.CreateAdministrator(emailAddress, password, firstName, lastName, accessLevel);
        }
        #endregion
    }
}
