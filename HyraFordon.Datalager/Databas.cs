using HyraFordon.Entiteter;
namespace HyraFordon.Datalager
{
    public sealed class Databas
    {
        private static Databas instans = null;
        private static object lockToken = new object();

        private static List<Användare> användare;
        private static List<Person> personer;
        private static List<Fordon> fordon;
        private static List<Station> stationer;

        private static int fordonID = 1;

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
                new Användare("1", "admin", "Administratör"),
                new Användare("2", "2", "Kund"),
                new Användare("zlat@gmail.com", "password2", "Kund"),
                new Användare("justin@gmail.com", "password3", "Kund"),
                new Användare("love@gmail.com", "admin", "Administratör"),
                new Användare("sam@gmail.com", "admin", "Administratör"),
                new Användare("charlie@gmail.com", "admin", "Administratör")
            };
            #endregion

            #region "Personer"
            personer = new List<Person>()
            {
                new Administratör(användare.Find(a => a.MejlAdress == "1"), "Test", "Testsson"),
                new Kund(användare.Find(a => a.MejlAdress == "2"), "Ronald", "Ronaldo"),
                new Kund(användare.Find(a => a.MejlAdress == "zlat@gmail.com"), "Zlat", "Bramovich"),
                new Kund(användare.Find(a => a.MejlAdress == "justin@gmail.com"), "Justin", "Bäver"),
                new Administratör(användare.Find(a => a.MejlAdress == "love@gmail.com"), "Love", "Holmgren"),
                new Administratör(användare.Find(a => a.MejlAdress == "sam@gmail.com"), "Sam", "Airey"),
                new Administratör(användare.Find(a => a.MejlAdress == "charlie@gmail.com"), "Charlie", "Löfving")

            };
            #endregion

            #region "Stationer"
            stationer = new List<Station>()
            {
                new Station("station1", 3, 3),
                new Station("station2", 3, 3),
                new Station("station3", 3, 2)
            };

            #endregion

            #region "Fordon"
            fordon = new List<Fordon>()
            {
                new Fordon(fordonID++, "Elscooter", 100, "Tillgänglig", stationer[0]),
                new Fordon(fordonID++, "Elscooter", 50, "Tillgänglig", stationer[0]),
                new Fordon(fordonID++, "Elscooter", 67, "Tillgänglig", stationer[1]),
                new Fordon(fordonID++, "Elspark", 89, "Tillgänglig", stationer[1]),
                new Fordon(fordonID++, "Elspark", 20, "Laddning", stationer[2]),
                new Fordon(fordonID++, "Elscooter", 100, "Tillgänglig", stationer[2])
            };
            #endregion
        }

        #region "Hämta metoder"
        //public List<Användare> HämtaAnvändare()
        //{
        //    return new List<Användare>(användare);
        //}

        /// <summary>
        /// Metod för att hämta användare baserat på mejladress. Mejladress fungerar som en unik identifierare
        /// </summary>
        /// <param name="mejlAdress"></param>
        /// <returns></returns>
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return användare.Find(a => a.MejlAdress == mejlAdress);
        }

        public Station HämtaStation(string stationNamn)
        {
            return stationer.Find(a => a.StationNamn == stationNamn);
        }
        public List<Station> HämtaStationer()
        {
            return new List<Station>(stationer);
        }
        public List<Fordon> HämtaFordonsFörStation(string stationNamn)
        {
            // Hämta stationen baserat på namn
            Station station = stationer.Find(s => s.StationNamn == stationNamn);

            // Kontrollera om stationen finns
            if (station == null)
            {
                return new List<Fordon>(); // Återvänd en tom lista om stationen inte hittas
            }

            // Filtrera fordonen som tillhör stationen
            return fordon.Where(f => f.TillhörStation == station).ToList();
        }
        /// <summary>
        /// Metod för att hämta person baserat på mejladress. Mejladress fungerar som en unik identifierare
        /// </summary>
        /// <param name="mejlAdress"></param>
        /// <returns></returns>
        public Person HämtaPerson(string mejlAdress)
        {
            return personer.Find(p => p.mejlAdress == mejlAdress);
        }
        #endregion

        #region "Hyrnings metoder"
        public void UppdateraFordonStatus(int fordonId, string nyStatus)
        {
            var fordonet = fordon.Find(f => f.FordonID == fordonId);
            if (fordonet != null)
            {
                fordonet.Status = nyStatus;
            }
        }

        public void LäggTillHyresHistorik(Hyrning hyrning)
        {
            // Spara hyrningshistorik, t.ex. till en lista eller databas
        }
        #endregion

        #region "Skapa användare"
        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            // Skapa en ny användare
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd, accessNivå);
            användare.Add(nyAnvändare); // Lägg till den i användarlistan

            Kund kund = new Kund(nyAnvändare, förnamn, efternamn);
            personer.Add(kund);

            return kund;
        }

        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd, accessNivå);
            användare.Add(nyAnvändare);

            Administratör administratör = new Administratör(nyAnvändare, förnamn, efternamn);
            personer.Add(administratör);

            return administratör;
        }
        #endregion

        #region "Metoder för fordon"
        public List<Fordon> HämtaFordon()
        {
            return new List<Fordon>(fordon);
        }
        public void TaBortFordon(int fordonID)
        {
            Fordon fordonet = fordon.Find(f => f.FordonID == fordonID);
            if (fordonet != null)
            {
                fordon.Remove(fordonet); // Ta bort från listan
            }
        }

        public void LäggTillFordon(Fordon nyttFordon)
        {
            nyttFordon.FordonID = fordonID++;
            fordon.Add(nyttFordon);
        }
        #endregion
    }
}