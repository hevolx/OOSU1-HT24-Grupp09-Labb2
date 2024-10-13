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
                new Kund(personID++, "Ronald", "Ronaldo"),
                new Kund(personID++, "Zlat", "Bramovich"),
                new Kund(personID++, "Justin", "Bäver"),
                new Administratör(personID++, "Love", "Holmgren"),
                new Administratör(personID++, "Sam", "Airey"),
                new Administratör(personID++, "Charlie", "Löfving")
            };
            #endregion

            #region "Användare"
            användare = new List<Användare>()
            {
                new Användare(användarID++, "1", "1"),
                new Användare(användarID++, "Ronald@gmail.com", "1"),
                new Användare(användarID++, "Zlat@gmail.com", "1"),
                new Användare(användarID++, "Justin@gmail.com", "1"),
                new Användare(användarID++, "Love@gmail.com", "1"),
                new Användare(användarID++, "Sam@gmail.com", "1"),
                new Användare(användarID++, "Charlie@gmail.com", "1")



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
    }
}