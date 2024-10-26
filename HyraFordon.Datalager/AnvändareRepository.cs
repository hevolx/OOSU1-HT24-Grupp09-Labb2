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
        /// <summary>
        /// Återger en användare från databasen baserat på mejladress.
        /// </summary>
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return databas.HämtaAnvändare(mejlAdress);
        }
        #endregion

        #region "Skapa användare (kund eller administratör)"
        /// <summary>
        /// Skapar en ny kund genom att skicka parametrar till databasen.
        /// </summary>
        public Användare SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }

        /// <summary>
        /// Skapar en ny administratör genom att skicka parametrar till databasen.
        /// </summary>
        public Användare SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return databas.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion
    }
}
