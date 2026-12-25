using Entities;
namespace DataLayer
{
    public sealed class Database
    {
        private static Database instance = null;
        private static object lockToken = new object();

        private static List<User> user;
        private static List<Vehicle> vehicles;
        private static List<Station> stations;

        private static int vehicleId = 1;

        private Database() { }
       
        /// <summary>
        /// Hämtar den unika instansen av Databas (singleton). 
        /// Om instansen inte redan är skapad, skapas den vid första begäran.
        /// </summary>
        public static Database Instance
        {
            get
            {
                lock (lockToken)
                {
                    if (instance == null)
                    {
                        instance = new Database();
                    }
                }
                return instance;
            }
        }

        static Database()
        {
            #region "Användare"
            user = new List<User>()
            {
                new User("erik@gmail.com", "admin", "Erik", "Svensson", "Administratör"),
                new User("johan@gmail.com", "banan123", "Johan", "Björnstad", "Kund")
            };
            #endregion

            #region "Stationer"
            stations = new List<Station>()
            {
                new Station("Soltorget Station"),
                new Station("Kungsbacken Station"),
                new Station("Vinterparken Station")
            };
            #endregion

            #region "Fordon"
            vehicles = new List<Vehicle>()
            {
                new Vehicle(vehicleId++, "Elscooter", 100, "Tillgänglig", stations[0]),
                new Vehicle(vehicleId++, "Elscooter", 50, "Tillgänglig", stations[0]),
                new Vehicle(vehicleId++, "Elscooter", 67, "Tillgänglig", stations[1]),
                new Vehicle(vehicleId++, "Elspark", 89, "Tillgänglig", stations[1]),
                new Vehicle(vehicleId++, "Elspark", 20, "Laddning", stations[2]),
                new Vehicle(vehicleId++, "Elscooter", 100, "Tillgänglig", stations[2])
            };
            #endregion
        }

        #region "Uppdatera fordon"
        /// <summary>
        /// Uppdatera antalet fordon vid varje station och uppdatera fordon baserat på aktuell status och tillgänglighet.
        /// </summary>
        public void UpdateVehicleCountAtStations()
        {
            foreach (var station in stations)
            {
                station.VehicleCount = vehicles.Count(f => f.AssignedStation == station);

                station.AvailableVehicleCount = vehicles.Count(f => f.AssignedStation == station && f.Status == "Tillgänglig");
            }
        }
        #endregion

        #region "Hämta metoder"
        /// <summary>
        /// Metod för att hämta användare baserat på mejladress. Mejladress fungerar som en unik identifierare
        /// </summary>
        /// <param name="emailAddress"></param>
        /// <returns>Returnerar en instans av användaren om den angivna mejladressen finns; annars null</returns>
        public User GetUser(string emailAddress)
        {
            return user.Find(a => a.EmailAddress == emailAddress);
        }

        /// <summary>
        /// Hämtar en lista över alla stationer i databasen.
        /// </summary>
        /// <returns> En lista av Station-objekt som representerar alla stationer. </returns>
        public List<Station> GetStations()
        {
            return new List<Station>(stations);
        }
        /// <summary>
        /// Hämtar en lista över fordon som är placerade vid den angivna stationen.
        /// </summary>
        /// <param name="stationName">Namnet på stationen för vilken fordonen ska hämtas.</param>
        /// <returns>En lista med fordon som tillhör den angivna stationen. 
        /// Om ingen station med det angivna namnet hittas; returnera en tom lista.</returns>
        public List<Vehicle> GetVehiclesAtStation(string stationName)
        {
            Station station = stations.Find(s => s.StationName == stationName);

            if (station == null)
            {
                return new List<Vehicle>();
            }
            return vehicles.Where(f => f.AssignedStation == station).ToList();
        }
        #endregion

        #region "Skapa användare (kund eller administratör)"
        /// <summary>
        /// Skapar en ny kund med angivna uppgifter och lägger till den i databasen.
        /// </summary>
        /// <returns>Den skapade kundinstansen.</returns>
        public User CreateCustomer(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {
            Customer customer = new Customer(emailAddress, password, firstName, lastName, accessLevel);
            user.Add(customer);

            return customer;
        }

        /// <summary>
        /// Skapar en ny administratör med angivna uppgifter och lägger till den i databasen.
        /// </summary>
        /// <returns>Den skapade administratörinstansen.</returns>
        public User CreateAdministrator(string emailAddress, string password, string firstName, string lastName, string accessLevel)
        {

            Administrator administrator = new Administrator(emailAddress, password, firstName, lastName, accessLevel);
            user.Add(administrator);

            return administrator;
        }
        #endregion

        #region "Metoder för fordon"
        /// <summary>
        /// Hämtar en lista över alla fordon som finns i databasen.
        /// </summary>
        /// <returns>En ny lista som innehåller alla fordon.</returns>
        public List<Vehicle> GetVehicles()
        {
            return new List<Vehicle>(vehicles);
        }

        /// <summary>
        /// Lägger till ett nytt fordon till listan och tilldelar det ett unikt FordonID.
        /// </summary>
        /// <param name="newVehicle">Det nya fordonet som ska läggas till i listan.</param>
        public void AddVehicle(Vehicle newVehicle)
        {
            newVehicle.VehicleId = vehicleId++;
            vehicles.Add(newVehicle);
        }

        /// <summary>
        /// Tar bort ett fordon från listan baserat på det angivna fordonID:t.
        /// Söker efter ett fordon med det specifika ID:t och tar bort det om det hittas.
        /// </summary>
        /// <param name="vehicleId">ID för det fordon som ska tas bort.</param>
        public void RemoveVehicle(int vehicleId)
        {
            Vehicle vehicle = vehicles.Find(f => f.VehicleId == vehicleId);
            if (vehicle != null)
            {
                vehicles.Remove(vehicle);
            }
        }
        #endregion
    }
}