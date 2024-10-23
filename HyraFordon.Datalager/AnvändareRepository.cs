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

        #region "Användare"
        //public List<Användare> HämtaAnvändare()
        //{
        //    return databas.HämtaAnvändare();
        //}
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return databas.HämtaAnvändare(mejlAdress);
        }
        #endregion

        #region "Gamla person"
        //Hämta metoder
        //public Person HämtaPerson(string mejlAdress)
        //{
        //    return databas.HämtaPerson(mejlAdress);
        //}
        #endregion

        #region "Skapa användare"
        public Användare SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }

        public Användare SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion
    }
}
