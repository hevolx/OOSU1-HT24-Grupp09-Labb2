using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace HyraFordon.Affärslager
{
    public class PersonKontroller
    {
        private PersonRepository personRepository = null;

        public PersonKontroller()
        {
            personRepository = new PersonRepository();
        }
        public List<Person> HämtaPersoner()
        {
            return personRepository.HämtaPersoner();
        }

        public Person HämtaPerson(int personID)
        {
            return personRepository.HämtaPerson(personID);
        }


        public Person SkapaKund(string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaKund(förnamn, efternamn, accessNivå);
        }

        public Person SkapaAdministratör(string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaAdministratör(förnamn, efternamn, accessNivå);
        }
    }
}
