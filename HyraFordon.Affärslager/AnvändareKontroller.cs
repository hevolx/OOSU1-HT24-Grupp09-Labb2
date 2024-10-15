using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class AnvändareKontroller
    {
        private AnvändareRepository användareRepository = null;
        private PersonRepository personRepository = null;
        public AnvändareKontroller()
        {
            användareRepository = new AnvändareRepository();
            personRepository = new PersonRepository();
        }
        public Session LoggaIn(string mejlAdress, string lösenOrd)
        {
            Användare användare = användareRepository.HämtaAnvändare(mejlAdress);

            if (användare != null && användare.VerifieraLösenord(lösenOrd))
            {
                return new Session(användare);
            }
            return null;
        }
        public List<Användare> HämtaAnvändare()
        {
            return användareRepository.HämtaAnvändare();
        }
        //public List<Person> HämtaPersoner()
        //{
        //    return personRepository.HämtaPersoner();
        //}
        public Användare HämtaAnvändare(string mejladress)
        {
            return användareRepository.HämtaAnvändare(mejladress); // Anropa Repository metod för att hämta användaren
        }
        public Användare SkapaAnvändare(Person person, string mejlAdress, string lösenOrd)
        {
            return användareRepository.SkapaAnvändare(person, mejlAdress, lösenOrd);
        }
    }
}
