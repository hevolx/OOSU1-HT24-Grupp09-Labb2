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

        #region "Hämta metoder"
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return personRepository.HämtaAnvändare(mejlAdress);
        }

        public Person HämtaPerson(string mejlAdress)
        {
            return personRepository.HämtaPerson(mejlAdress);
        }
        #endregion

        #region "Skapa användare"
        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaKund(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
 
        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            return personRepository.SkapaAdministratör(mejlAdress, lösenOrd, förnamn, efternamn, accessNivå);
        }
        #endregion

        #region "Visa personuppgifter"
        public string VisaPersonuppgifter(string mejlAdress)
        {
            Person p = personRepository.HämtaPerson(mejlAdress);

            // Formatera och returnera kundens personuppgifter som en sträng
            return $"Namn: {p.FörNamn} {p.EfterNamn}\n" +
                   $"Mejl: {p.mejlAdress}\n" +
                   $"Accessnivå: {p.AccessNivå}";
        }
        #endregion
    }
}
