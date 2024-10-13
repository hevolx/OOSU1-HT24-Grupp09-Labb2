using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class AnvändareKontroller
    {
        private AnvändareRepository användareRepository = null;
        //private PersonRepository personRepository = null; Lägga till?
        public AnvändareKontroller()
        {
            användareRepository = new AnvändareRepository();
        }
        public Session LoggaIn(string mejlAdress, string lösenOrd)
        {
            Användare användare = användareRepository.HämtaAnvändare(mejlAdress);

            if (användare != null && användare.VerifieraLösenord(lösenOrd))  // Använd metoden för verifiering
            {
                return new Session(användare);  // Skapa en ny session om inloggningen lyckas
            }

            return null;  // Returnera null om inloggningen misslyckas
        }


        public List<Användare> HämtaAnvändare()
        {
            return användareRepository.HämtaAnvändare();
        }
    }
}
