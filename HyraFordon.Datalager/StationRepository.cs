using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Datalager
{
    public class StationRepository
    {
        private Databas databas;

        public StationRepository()
        {
            databas = Databas.Instans;
        }

        /// <summary>
        /// Hämta en lista över alla stationer via databasen.
        /// </summary>
        /// <returns>En lista med stationer som finns i databasen.</returns>
        public List<Station> HämtaStationer()
        {
            return databas.HämtaStationer();
        }

        /// <summary>
        /// Hämtar en lista över fordon som är placerade vid den angivna stationen via databasen.
        /// </summary>
        /// <param name="stationNamn">Namnet på stationen vars fordon ska hämtas.</param>
        /// <returns>En lista med fordon som är placerade vid den angivna stationen hämtad från databasen.</returns>
        public List<Fordon> HämtaFordonPlaceradStation(string stationNamn)
        {
            return databas.HämtaFordonPlaceradStation(stationNamn);
        }
    }
}
