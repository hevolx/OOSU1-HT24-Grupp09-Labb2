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
            List<Person> personerLista = new List<Person>();
            Kund kund1 = new Kund(01, "Dick", "Dicksson", "Kund");
            Kund kund2 = new Kund(02, "Jonjo", "Shelvy", "Kund");
            Kund kund3 = new Kund(03, "Cesc", "Fabregas", "Kund");
            Administratör admin1 = new Administratör(04, "Peter", "Chrouch", "Admin");
            Administratör admin2 = new Administratör(05, "Diogo", "Dalot", "Admin");
            Administratör admin3 = new Administratör(06, "Alan", "Pardew", "Admin");
            personerLista.Add(kund1);
            personerLista.Add(kund2);
            personerLista.Add(kund3);
            personerLista.Add(admin1);
            personerLista.Add(admin2);
            personerLista.Add(admin3);
            #endregion




            #region "Användare"
            användare = new List<Användare>()
            {
                new Användare(användarID++, personerLista.Find(p => p.PersonID == 01), "1", "1"),
                new Användare(användarID++, personerLista.Find(p => p.PersonID == 02), "Jonjo@gmail.com", "1"),
                new Användare(användarID++, personerLista.Find(p => p.PersonID == 03), "Cesc@gmail.com", "1"),
                new Användare(användarID++, personerLista.Find(p => p.PersonID == 04), "Peter@gmail.com", "admin"),
                new Användare(användarID++, personerLista.Find(p => p.PersonID == 05), "Diogo@gmail.com", "admin"),
                new Användare(användarID++, personerLista.Find(p => p.PersonID == 06), "Alan@gmail.com", "admin")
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

        public List<Användare> HämtaAnvändare()
        {
            return new List<Användare>(användare);
        }

        public Användare HämtaAnvändare(string mejlAdress)
        {
            return användare.Find(användare => (användare.MejlAdress == mejlAdress));
        }

        public Användare SkapaAnvändare(Person person, string mejlAdress, string lösenord)
        {
            if (användare.Find(a => a.MejlAdress == mejlAdress) != null)
                throw new Exception($"Användaren {mejlAdress} finns redan.");

            Användare användaren = new Användare(användarID++, person, mejlAdress, lösenord);
            användare.Add(användaren);
            return användaren;
        }

        //public List<Person> HämtaPersoner()
        //{
        //    return new List<Person>(personer);
        //}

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
    }
}