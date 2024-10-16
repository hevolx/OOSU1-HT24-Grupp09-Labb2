namespace HyraFordon.Entiteter
{
    public class Administratör : Person
    {
        public Administratör(Användare användare, string förNamn, string efterNamn)
            : base(användare, förNamn, efterNamn)
        {
        }
    }
}
