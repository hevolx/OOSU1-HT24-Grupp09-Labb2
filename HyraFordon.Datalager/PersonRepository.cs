using HyraFordon.Entiteter;

namespace HyraFordon.Datalager
{
    public class PersonRepository
    {
        private Databas databas;
        public PersonRepository()
        {
            databas = Databas.Instans;
        }
        //public List<Person> HämtaPersoner()
        //{
        //    return databas.HämtaPersoner();
        //}
        public Person SkapaKund(string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaKund(förnamn, efternamn, accessNivå);
        }

        public Person SkapaAdministratör(string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaAdministratör(förnamn, efternamn, accessNivå);
        }
    }
}
