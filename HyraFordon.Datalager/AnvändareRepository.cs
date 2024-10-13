using HyraFordon.Entiteter;

namespace HyraFordon.Datalager
{
    public class AnvändareRepository
    {
        private Databas databas;
        public AnvändareRepository()
        {
            databas = Databas.Instans;
        }
        public List<Användare> HämtaAnvändare()
        {
            return databas.HämtaAnvändare();
        }
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return databas.HämtaAnvändare(mejlAdress);
        }
        public Användare SkapaAnvändare(Person person, string mejlAdress, string lösenOrd)
        {
            return databas.SkapaAnvändare(person, mejlAdress, lösenOrd);
        }
    }
}
