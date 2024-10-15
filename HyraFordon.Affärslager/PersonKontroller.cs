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
        //public List<Person> HämtaPersoner()
        //{
        //    return personRepository.HämtaPersoner();
        //}

        //public Person HämtaPerson(int personID)
        //{
        //    return personRepository.HämtaPerson(personID);
        //}


        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        public string VisaKund(string mejlAdress)
        {
            Person kund = personRepository.VisaKund(mejlAdress);

            // Formatera och returnera kundens personuppgifter som en sträng
            return $"Namn: {kund.FörNamn} {kund.EfterNamn}\n" +
                   $"Mejl: {kund.mejlAdress}\n" +
                   $"Accessnivå: {kund.AccessNivå}";
        }

        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
    }
}
