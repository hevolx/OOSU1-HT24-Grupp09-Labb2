namespace HyraFordon.Entiteter
{
    public class Session
    {
        public Användare Användare { get; private set; }

        public Session(Användare användare)
        {
            this.Användare = användare;
        }
    }

}
