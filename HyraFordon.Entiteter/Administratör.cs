namespace HyraFordon.Entiteter
{
    public class Administratör : Person
    {
        public Administratör(int personID, string förNamn, string efterNamn, string accessNivå)
            : base(personID, förNamn, efterNamn, accessNivå)
        {
        }
    }
}
