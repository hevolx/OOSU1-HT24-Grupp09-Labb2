namespace Entities
{
    public class Administrator : User
    {
        // Konstruktor
        public Administrator(string emailAddress, string password, string firstName, string lastName, string accessLevel)
            : base(emailAddress, password, firstName, lastName, accessLevel)
        {
        }
    }
}
