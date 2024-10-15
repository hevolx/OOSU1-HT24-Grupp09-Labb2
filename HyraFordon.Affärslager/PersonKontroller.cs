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

        // Metod för att hämta kund baserat på mejladress
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return personRepository.HämtaAnvändare(mejlAdress);
        }

        #region "Kund"
        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion

        #region "Administratör"
        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion

        public string HämtaPersonuppgifter(string mejlAdress)
        {
            Person p = personRepository.HämtaPersonuppgifter(mejlAdress);

            // Formatera och returnera kundens personuppgifter som en sträng
            return $"Namn: {p.FörNamn} {p.EfterNamn}\n" +
                   $"Mejl: {p.mejlAdress}\n" +
                   $"Accessnivå: {p.AccessNivå}";
        }
    }
}
