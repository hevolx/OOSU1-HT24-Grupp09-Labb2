using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class AnvändareKontroller
    {
        // Egenskap
        private AnvändareRepository användareRepository = null;
        
        // Konstruktor
        public AnvändareKontroller()
        {
            användareRepository = new AnvändareRepository();
        }

        #region "Användare"
        /// <summary>
        /// Loggar in en användare baserat på mejladress och lösenord.
        /// </summary>
        /// <param name="mejlAdress">Mejladressen för den användare som ska loggas in.</param>
        /// <param name="lösenOrd">Lösenordet för att verifiera användaren.</param>
        /// <returns>
        /// En ny instans av Session om inloggningen lyckas; annars null
        /// </returns>
        public Session LoggaIn(string mejlAdress, string lösenOrd)
        {
            Användare användare = användareRepository.HämtaAnvändare(mejlAdress);

            if (användare != null && användare.VerifieraLösenord(lösenOrd))
            {
                return new Session(användare);
            }
            return null;
        }

        //// <summary>
        /// Hämtar en användare baserat på mejladress, via användarerepository.
        /// </summary>
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return användareRepository.HämtaAnvändare(mejlAdress);
        }
        #endregion

        #region "Skapa användare (kund eller administratör)"
        /// <summary>
        /// Skapar en ny kund genom att skicka parametrar till användarerepository.
        /// </summary>
        public Användare SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return användareRepository.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }

        /// <summary>
        /// Skapar en ny administratör genom att skicka parametrar till användarerepository.
        /// </summary>
        public Användare SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return användareRepository.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion
    }
}
