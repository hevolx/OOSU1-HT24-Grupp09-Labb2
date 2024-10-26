namespace HyraFordon.Entiteter
{
    public class Administratör : Användare
    {
        // Konstruktor
        public Administratör(string mejlAdress, string lösenOrd, string förNamn, string efterNamn, string accessNivå)
            : base(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå)
        {
        }
    }
}
