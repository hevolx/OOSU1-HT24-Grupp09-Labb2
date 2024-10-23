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
            //personRepository = new PersonRepository(); TA BORT
        }
        public Session LoggaIn(string mejlAdress, string lösenOrd)
        {
            Användare användare = användareRepository.HämtaAnvändare(mejlAdress);

            if (användare != null && användare.VerifieraLösenord(lösenOrd))
            {
                return new Session(användare);
            }
            return new Session(användare);
        }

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
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return användareRepository.HämtaAnvändare(mejlAdress);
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
