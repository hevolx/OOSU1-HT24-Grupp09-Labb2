namespace HyraFordon.Entiteter
{
    public class Session
    {
        public Användare Användare { get; set; }
        public Session(Användare användare)
        {
            Användare = användare;
        }
    }
}
