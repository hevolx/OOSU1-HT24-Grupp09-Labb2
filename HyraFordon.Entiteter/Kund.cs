namespace HyraFordon.Entiteter
{
    public class Kund : Person
    {
        public Kund(int personID, string förNamn, string efterNamn, string accessNivå)
            : base(personID, förNamn, efterNamn, accessNivå)
        {
        }
    }
}
