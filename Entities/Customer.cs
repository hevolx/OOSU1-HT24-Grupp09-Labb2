namespace Entities
{
    public class Customer : User
    {
        // Konstruktor
        public Customer(string emailAddress, string password, string firstName, string lastName, string accessLevel)
            : base(emailAddress, password, firstName, lastName, accessLevel)
        {
        }
    }
}
