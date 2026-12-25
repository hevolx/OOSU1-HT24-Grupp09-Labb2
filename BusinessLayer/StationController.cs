using DataLayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class StationController
    {
        private StationRepository stationRepository = null;

        public StationController() 
        { 
            stationRepository = new StationRepository();
        }
        /// <summary>
        /// Hämtar en lista över alla stationer genom stationenrepository.
        /// </summary>
        /// <returns>En lista med stationer, hämtad från databasen.</returns>
        public List<Station> GetStations()
        {
            return stationRepository.GetStations();
        }

        /// <summary>
        /// Hämtar en lista över fordon som är placerade vid den angivna stationen genom stationrepository.
        /// </summary>
        /// <param name="stationName">Namnet på stationen vars fordon ska hämtas.</param>
        /// <returns>En lista med fordon som är placerade vid den angivna stationen, hämtad från databasen.</returns>
        public List<Vehicle> GetVehiclesAtStation(string stationName)
        {
            return stationRepository.GetVehiclesAtStation(stationName);
        }
    }
}
