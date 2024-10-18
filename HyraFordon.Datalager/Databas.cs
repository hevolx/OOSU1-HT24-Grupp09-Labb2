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
                new Station("Soltorget Station"),
                new Station("Kungsbacken Station"),
                new Station("Vinterparken Station")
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
        public void bajs()
        {
            foreach (var fordon in fordon) // där fordonList är din lista med fordon
            {
                // Anta att TillhörStation är av typen Station
                Station station = fordon.TillhörStation;
                station.LäggTillFordon(fordon);
            }
        }

        #region "Hämta metoder"
        /// <summary>
        /// Metod för att hämta användare baserat på mejladress. Mejladress fungerar som en unik identifierare
        /// </summary>
        /// <param name="mejlAdress"></param>
        /// <returns></returns>
        public Användare HämtaAnvändare(string mejlAdress)
        {
            return användare.Find(a => a.MejlAdress == mejlAdress);
        }

        /// <summary>
        /// Hämtar en station baserat på det angivna stationnamnet.
        /// </summary>
        /// <param name="stationNamn">Namnet på stationen som ska hämtas.</param>
        /// <returns>En instans av Station om stationen finns</returns>
        public Station HämtaStation(string stationNamn)
        {
            return stationer.Find(a => a.StationNamn == stationNamn);
        }

        /// <summary>
        /// Hämtar en lista över alla stationer i databasen.
        /// </summary>
        /// <returns>
        /// En lista av Station-objekt som representerar alla stationer.
        /// </returns>
        public List<Station> HämtaStationer()
        {
            return new List<Station>(stationer);
        }
        /// <summary>
        /// Hämtar en lista över fordon som är placerade vid en specifik station.
        /// </summary>
        /// <param name="stationNamn">Namnet på stationen för vilken fordonen ska hämtas.</param>
        /// <returns>En lista med fordon som tillhör den angivna stationen. 
        /// Om ingen station med det angivna namnet hittas, returneras en tom lista.</returns>
        public List<Fordon> HämtaFordonPlaceradStation(string stationNamn)
        {
            Station station = stationer.Find(s => s.StationNamn == stationNamn);

            if (station == null)
            {
                return new List<Fordon>();
            }
            else
            {
                return fordon.Where(f => f.TillhörStation == station).ToList();
            }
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
        //public void UppdateraFordonStatus(int fordonID, string nyStatus)
        //{
        //    var fordonet = fordon.Find(f => f.FordonID == fordonID);
        //    if (fordonet != null)
        //    {
        //        fordonet.Status = nyStatus;
        //    }
        //}

        public void LäggTillÅkHistorik(Hyrning hyrning)
        {
            // Spara hyrningshistorik, t.ex. till en lista eller databas
        }
        #endregion

        #region "Skapa användare"
        /// <summary>
        /// Skapar en ny kund med angivna uppgifter och lägger till den i databasen.
        /// </summary>
        /// <returns>Den skapade kundinstansen.</returns>
        public Person SkapaKund(string mejlAdress, string lösenOrd, string förnamn, string efternamn, string accessNivå)
        {
            // Skapa en ny användare
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd, accessNivå);
            användare.Add(nyAnvändare); // Lägg till den i användarlistan

            Kund kund = new Kund(nyAnvändare, förnamn, efternamn);
            personer.Add(kund);

            return kund;
        }

        public Person SkapaAdministratör(string mejlAdress, string lösenOrd, string förNamn, string efterNamn, string accessNivå)
        {
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd, accessNivå);
            användare.Add(nyAnvändare);

            Administratör administratör = new Administratör(nyAnvändare, förNamn, efterNamn);
            personer.Add(administratör);

            return administratör;
        }
        #endregion

        #region "Metoder för fordon"
        /// <summary>
        /// Hämtar en lista över alla fordon som finns i databasen.
        /// </summary>
        /// <returns>En ny lista som innehåller alla fordon.</returns>
        public List<Fordon> HämtaFordon()
        {
            return new List<Fordon>(fordon);
        }

        /// <summary>
        /// Lägger till ett nytt fordon till listan och tilldelar det ett unikt FordonID.
        /// </summary>
        /// <param name="nyttFordon">Det nya fordonet som ska läggas till i listan.</param>
        public void LäggTillFordon(Fordon nyttFordon)
        {
            nyttFordon.FordonID = fordonID++;
            fordon.Add(nyttFordon);
        }
       
        /// <summary>
        /// Tar bort ett fordon från listan baserat på det angivna fordonID:t.
        /// Söker efter ett fordon med det specifika ID:t och tar bort det om det hittas.
        /// </summary>
        /// <param name="fordonID">ID för det fordon som ska tas bort.</param>
        public void TaBortFordon(int fordonID)
        {
            Fordon fordonet = fordon.Find(f => f.FordonID == fordonID);
            if (fordonet != null)
            {
                fordon.Remove(fordonet);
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