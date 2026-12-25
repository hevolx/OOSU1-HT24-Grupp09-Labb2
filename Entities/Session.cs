namespace Entities
{
    public class Session
    {
        // Egenskap
        private User user { get; set; }

        // Konstruktor
        public Session(User user)
        {
            this.user = user;
        }

        public User User
        {
            get { return user; }
            set { user = value; }
        }
    }
}
