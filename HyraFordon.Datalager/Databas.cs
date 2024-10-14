using HyraFordon.Entiteter;
namespace HyraFordon.Datalager
{
    public sealed class Databas
    {
        private static Databas instans = null;
        private static object lockToken = new object();

        //private static List<Administratör> administratörer;
        private static List<Användare> användare;
        private static List<Fordon> fordon;
        //private static List<Konto> konton;
        //private static List<Kund> kunder;
        private static List<Person> personer;
        //private static List<Station> stationer;

        private static int personID = 1;
        private static int användarID = 1;
        private static int fordonID = 1;
        /*
         * public List<Utbildning> ValdaUtbildningar { get; set; } = new List<Utbildning>();
         * public List<Lärare> ValdaLärare { get; set; } = new List<Lärare>();
         * public List<Sal> ValdaSalar { get; set; } = new List<Sal>();
        */

        private Databas() { }
        public static Databas Instans
        {
            get
            {
                lock (lockToken)
                {
                    if (instans == null)
                    {
                        instans = new Databas();
                    }
                }
                return instans;
            }
        }

        static Databas()
        {
            #region "Personer"
            personer = new List<Person>()
            {
                new Kund(personID++, "1", "1", "Kund"),
                new Kund(personID++, "Ronald", "Ronaldo", "Kund"),
                new Kund(personID++, "Zlat", "Bramovich", "Kund"),
                new Kund(personID++, "Justin", "Bäver", "Kund"),
                new Administratör(personID++, "Love", "Holmgren", "Administratör"),
                new Administratör(personID++, "Sam", "Airey", "Administratör"),
                new Administratör(personID++, "Charlie", "Löfving", "Administratör")
            };
            #endregion

            #region "Användare"
            användare = new List<Användare>()
            {
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "1", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "Ronald@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "Zlat@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "Justin@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "Love@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "Sam@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == personID++), "Charlie@gmail.com", "1")
            };
            #endregion


            #region "Fordon"
            fordon = new List<Fordon>()
            {
                new Fordon(fordonID++, "Scoter", 100, "Tillgänglig"),
                new Fordon(fordonID++, "Scoter", 50, "Tillgänglig"),
                new Fordon(fordonID++, "Scoter", 67, "Tillgänglig"),
                new Fordon(fordonID++, "Scoter", 89, "Tillgänglig"),
                new Fordon(fordonID++, "Scoter", 20, "Laddning"),
                new Fordon(fordonID++, "Scoter", 100, "Tillgänglig")
            };
            #endregion
        }

        #region "Användare"
        public List<Användare> HämtaAnvändare()
        {
            return new List<Användare>(användare);
        }

        //public Användare HämtaAnvändare(int användarID)
        //{
        //    return användare.Find(a => (a.AnvändarID == användarID));
        //}

        public Användare HämtaAnvändaren(string mejlAdress)
        {
            //if (användare.Find(a => a.MejlAdress == mejlAdress) == null)
            //    throw new Exception($"Mejladressen {mejlAdress} finns inte.");
            return användare.Find(användare => användare.MejlAdress == mejlAdress);
        }

        public Användare SkapaAnvändare(Person person, string mejlAdress, string lösenord)
        {
            if (användare.Find(a => a.MejlAdress == mejlAdress) != null)
                throw new Exception($"Mejladressen {mejlAdress} finns redan.");

            Användare användaren = new Användare(användarID++, person, mejlAdress, lösenord);
            användare.Add(användaren);
            return användaren;
        }
        #endregion

        #region "Personer"
        public List<Person> HämtaPersoner()
        {
            return new List<Person>(personer);
        }

        public Person HämtaPerson(int personId)
        {
            return personer.Find(person => (person.PersonID == personId));
        }

        public Person SkapaKund(string förnamn, string efternamn, string accessNivå)
        {
            Kund kund = new Kund(personID++, förnamn, efternamn, accessNivå);
            personer.Add(kund);
            return kund;
        }

        public Person SkapaAdministratör(string förnamn, string efternamn, string accessNivå)
        {
            Administratör administratör = new Administratör(++personID, förnamn, efternamn, accessNivå);
            personer.Add(administratör);
            return administratör;
        }
        #endregion
    }
}