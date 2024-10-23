using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class AnvändareKontroller
    {
        private AnvändareRepository användareRepository = null;
        public AnvändareKontroller()
        {
            användareRepository = new AnvändareRepository();
        }

        #region "Användare"
        public Session LoggaIn(string mejlAdress, string lösenOrd)
        {
            Användare användare = användareRepository.HämtaAnvändare(mejlAdress);

            if (användare != null && användare.VerifieraLösenord(lösenOrd))
            {
                return new Session(användare);
            }
            return new Session(användare);
        }

        public Användare HämtaAnvändare(string mejlAdress)
        {
            return användareRepository.HämtaAnvändare(mejlAdress);
        }
        #endregion

        #region "Gamla person"
        //Hämta metoder

        //public Person HämtaPerson(string mejlAdress)
        //{
        //    return användareRepository.HämtaPerson(mejlAdress);
        //}
        #endregion

        #region "Skapa användare"
        public Användare SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return användareRepository.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }

        public Användare SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return användareRepository.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion
    }
}
