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
            #region "Användare"
            användare = new List<Användare>()
            {
                new Användare("ronald@gmail.com", "password1"),
                new Användare("zlat@gmail.com", "password2"),
                new Användare("justin@gmail.com", "password3"),
                new Användare("love@gmail.com", "admin"),
                new Användare("sam@gmail.com", "admin"),
                new Användare("charlie@gmail.com", "admin")
            };
            #endregion

            #region "Personer"
            personer = new List<Person>()
            {
                new Kund(användare.Find(a => a.MejlAdress == "ronald@gmail.com"), "Ronald", "Ronaldo", "Kund"),
                new Kund(användare.Find(a => a.MejlAdress == "zlat@gmail.com"), "Zlat", "Bramovich", "Kund"),
                new Kund(användare.Find(a => a.MejlAdress == "justin@gmail.com"), "Justin", "Bäver", "Kund"),
                new Administratör(användare.Find(a => a.MejlAdress == "love@gmail.com"), "Love", "Holmgren", "Administratör"),
                new Administratör(användare.Find(a => a.MejlAdress == "sam@gmail.com"), "Sam", "Airey", "Administratör"),
                new Administratör(användare.Find(a => a.MejlAdress == "charlie@gmail.com"), "Charlie", "Löfving", "Administratör")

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
        #endregion

        #region "Personer"
        //public List<Person> HämtaPersoner()
        //{
        //    return new List<Person>(personer);
        //}

        //public Person HämtaPerson(int personId)
        //{
        //    return personer.Find(person => (person.PersonID == personId));
        //}

        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            // Skapa en ny användare
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd);
            användare.Add(nyAnvändare); // Lägg till den i användarlistan

            Kund kund = new Kund(nyAnvändare, förnamn, efternamn, accessNivå);
            personer.Add(kund);
            return kund;
        }
        public Person VisaKund(string mejlAdress)
        {
            // Hitta personen baserat på mejladressen
            return personer.Find(p => p.mejlAdress == mejlAdress);
        }

        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            // Skapa en ny användare
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd);
            användare.Add(nyAnvändare); // Lägg till den i användarlistan

            // Skapa en ny administratör och koppla den till användaren
            Administratör administratör = new Administratör(nyAnvändare, förnamn, efternamn, accessNivå);
            personer.Add(administratör); // Lägg till administratören i personlistan

            return administratör; // Returnera den skapade administratören
        }
        #endregion
    }
}