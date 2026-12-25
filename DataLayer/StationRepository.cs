using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class StationRepository
    {
        private Database database;

        public StationRepository()
        {
            database = Database.Instance;
        }

        /// <summary>
        /// Hämta en lista över alla stationer via databasen.
        /// </summary>
        /// <returns>En lista med stationer som finns i databasen.</returns>
        public List<Station> GetStations()
        {
            return database.GetStations();
        }

        /// <summary>
        /// Hämtar en lista över fordon som är placerade vid den angivna stationen via databasen.
        /// </summary>
        /// <param name="stationName">Namnet på stationen vars fordon ska hämtas.</param>
        /// <returns>En lista med fordon som är placerade vid den angivna stationen hämtad från databasen.</returns>
        public List<Vehicle> GetVehiclesAtStation(string stationName)
        {
            return database.GetVehiclesAtStation(stationName);
        }
    }
}
