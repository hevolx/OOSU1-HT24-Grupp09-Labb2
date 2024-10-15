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
        //public Person HämtaPerson(int personId)
        //{
        //    return databas.HämtaPerson(personId);
        //}
        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        public Person VisaKund(string mejlAdress)
        {
            // Anropa metoden i Databas för att hämta kunden
            return databas.VisaKund(mejlAdress);
        }

        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }

    }
}
