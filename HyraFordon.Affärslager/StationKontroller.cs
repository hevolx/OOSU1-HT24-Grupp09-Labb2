using HyraFordon.Datalager;
using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyraFordon.Affärslager
{
    public class StationKontroller
    {
        private StationRepository stationRepository = null;

        public StationKontroller() 
        { 
            stationRepository = new StationRepository();
        }
        /// <summary>
        /// Hämtar en lista över alla stationer från stationens repository.
        /// </summary>
        /// <returns>En lista med stationer som finns i repositoryt.</returns>
        public List<Station> HämtaStationer()
        {
            return stationRepository.HämtaStationer();
        }

        /// <summary>
        /// Hämtar en lista över fordon som är placerade vid den angivna stationen genom stationrepository.
        /// </summary>
        /// <param name="stationNamn">Namnet på stationen vars fordon ska hämtas.</param>
        /// <returns>En lista med fordon som är placerade vid den angivna stationen, hämtad från databasen.</returns>
        public List<Fordon> HämtaFordonPlaceradStation(string stationNamn)
        {
            return stationRepository.HämtaFordonPlaceradStation(stationNamn);
        }

    }
}
