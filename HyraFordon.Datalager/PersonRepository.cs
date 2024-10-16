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
        #region "Hämta metoder"
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return databas.HämtaAnvändare(mejlAdress);
        }

        public Person HämtaPerson(string mejlAdress)
        {
            return databas.HämtaPerson(mejlAdress);
        }
        #endregion

        #region "Skapa användare"
        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }

        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion

    }
}
