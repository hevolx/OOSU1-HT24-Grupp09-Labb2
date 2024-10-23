namespace HyraFordon.Entiteter
{
    public class Kund : Användare
    {
        public Kund(string mejlAdress, string lösenOrd, string förNamn, string efterNamn, string accessNivå)
            : base(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå)
        {
        }
    }
}
