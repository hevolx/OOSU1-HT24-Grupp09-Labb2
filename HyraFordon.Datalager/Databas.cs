using HyraFordon.Entiteter;
namespace HyraFordon.Datalager
{
    public sealed class Databas
    {
        private static Databas instans = null;
        private static object lockToken = new object();

        
        private static List<Användare> användare;
        private static List<Fordon> fordon;       
        private static List<Person> personer;      
        private static List<Station> stationer;

        private static int personID = 1;
        private static int användarID = 1;
        private static int fordonID = 1;
        private static int stationID = 1;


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
            List<Person> personer = new List<Person>();
            Kund kund1 = new Kund(01, "Dick", "Dicksson", "Kund");
            Kund kund2 = new Kund(02, "Jonjo", "Shelvy", "Kund");
            Kund kund3 = new Kund(03, "Cesc", "Fabregas", "Kund");
            Administratör admin1 = new Administratör(04, "Peter", "Chrouch", "Admin");
            Administratör admin2 = new Administratör(05, "Diogo", "Dalot", "Admin");
            Administratör admin3 = new Administratör(06, "Alan", "Pardew", "Admin");
            personer.Add(kund1);
            personer.Add(kund2);
            personer.Add(kund3);
            personer.Add(admin1);
            personer.Add(admin2);
            personer.Add(admin3);
            #endregion




            #region "Användare"
            användare = new List<Användare>()
            {
                new Användare(användarID++, personer.Find(p => p.PersonID == 01), "1", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == 02), "Jonjo@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == 03), "Cesc@gmail.com", "1"),
                new Användare(användarID++, personer.Find(p => p.PersonID == 04), "Peter@gmail.com", "admin"),
                new Användare(användarID++, personer.Find(p => p.PersonID == 05), "Diogo@gmail.com", "admin"),
                new Användare(användarID++, personer.Find(p => p.PersonID == 06), "Alan@gmail.com", "admin")
            };
            #endregion


            #region "Stationer"
            // Vi skapar tomma stationer med fordonsslistor
            stationer = new List<Station>()
        {
            new Station("Central Station", 0, 0, new List<Fordon>()),
            new Station("North Station", 0, 0, new List<Fordon>()),
            new Station("South Station", 0, 0, new List<Fordon>())
        };
            #endregion

            #region "Fordon"
            // Skapa fordon och tilldela dem till stationer
            fordon = new List<Fordon>()
        {
            new Fordon(fordonID++, "Elspark", 100, "Tillgänglig", stationer[0]),
            new Fordon(fordonID++, "Elspark", 75, "Tillgänglig", stationer[1]),
            new Fordon(fordonID++, "Scooter", 50, "Underhåll", stationer[2])
        };

            // Lägg till fordon i respektive stations fordonslista
            stationer[0].LäggTillFordon(fordon[0]);
            stationer[1].LäggTillFordon(fordon[1]);
            stationer[2].LäggTillFordon(fordon[2]);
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
        // Metoder för att hantera stationer
        public List<Station> HämtaStationer()
        {
            return new List<Station>(stationer);
        }

        public Station HämtaStation(string stationNamn)
        {
            return stationer.Find(station => station.StationNamn == stationNamn);
        }

        public Station SkapaStation(string namn)
        {
            Station station = new Station(namn, 0, 0, new List<Fordon>());
            stationer.Add(station);
            return station;
        }

        // Metoder för att hantera fordon
        public List<Fordon> HämtaFordon()
        {
            return new List<Fordon>(fordon);
        }

        public Fordon HämtaFordon(int fordonID)
        {
            return fordon.Find(f => f.fordonId == fordonID);
        }

        public Fordon SkapaFordon(string typ, int batteriNivå, string status, Station plats)
        {
            Fordon nyttFordon = new Fordon(fordonID++, typ, batteriNivå, status, plats);
            fordon.Add(nyttFordon);
            plats.LäggTillFordon(nyttFordon);
            return nyttFordon;
        }

    }
}