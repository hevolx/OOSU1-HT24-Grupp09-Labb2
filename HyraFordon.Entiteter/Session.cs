namespace HyraFordon.Entiteter
{
    public class Session
    {
        // Egenskap
        private Användare användare { get; set; }

        // Konstruktor
        public Session(Användare användare)
        {
            this.användare = användare;
        }

        public Användare Användare
        {
            get { return användare; }
            set { användare = value; }
        }
    }
}
