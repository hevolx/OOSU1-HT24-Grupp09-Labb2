namespace HyraFordon.Entiteter
{
    public class Kund : Person
    {
        public Kund(Användare användare, string förNamn, string efterNamn)
            : base(användare, förNamn, efterNamn)
        {
        }
    }
}
