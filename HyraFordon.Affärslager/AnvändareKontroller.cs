using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class AnvändareKontroller
    {
        private AnvändareRepository användareRepository = null;
        //private PersonRepository personRepository = null;
        public AnvändareKontroller()
        {
            användareRepository = new AnvändareRepository();
            //personRepository = new PersonRepository(); TA BORT
        }
        #region "Tog bort denna, men om något fackar, ta tillbaka"
        /*
        public Session LoggaIn(string mejlAdress, string lösenOrd)
        {
            Användare användare = användareRepository.HämtaAnvändaren(mejlAdress);

            if (användare != null && användare.VerifieraLösenord(lösenOrd))
            {
                return new Session(användare);
            }
            return null;
        }*/
        #endregion
        //public List<Person> HämtaPersoner()
        //{
        //    return personRepository.HämtaPersoner();
        //}

        //public Person HämtaPerson(int personID)
        //{
        //    return personRepository.HämtaPerson(personID);
        //}

        #region "Användare"
        //public List<Användare> HämtaAnvändare()
        //{
        //    return användareRepository.HämtaAnvändare();
        //}
        public Användare HämtaAnvändaren(string mejlAdress)
        {
            return användareRepository.HämtaAnvändaren(mejlAdress);
        }
        //public Användare HämtaAnvändaren(int användarID)
        //{
        //    return användareRepository.HämtaAnvändaren(användarID);
        //}
        //public Användare SkapaAnvändaren(Person person, string mejlAdress, string lösenOrd)
        //{
        //    return användareRepository.SkapaAnvändaren(person, mejlAdress, lösenOrd);
        //}
        #endregion
    }
}
