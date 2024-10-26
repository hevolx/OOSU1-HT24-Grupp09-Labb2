namespace HyraFordon.Entiteter
{
    public class Session
    {
        public Användare användare { get; set; }
        public Session(Användare användare)
        {
            this.användare = användare;
        }
        //public Användare Användare
        //{
        //    get { return användare; }
        //    set { användare = value; }
        //}
    }
}
