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
        }
        public List<Användare> HämtaAnvändare()
        {
            return användareRepository.HämtaAnvändare();
        }
    }
}
