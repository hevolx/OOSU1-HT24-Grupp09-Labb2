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
        public Station HämtaStation(string stationNamn)
        {
            return stationRepository.HämtaStation(stationNamn);
        }
        public List<Station> HämtaStationer()
        {
            return stationRepository.HämtaStationer();
        }
        public List<Fordon> HämtaFordonPlaceradStation(string stationNamn)
        {
            return stationRepository.HämtaFordonPlaceradStation(stationNamn);
        }

    }
}
