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
        public Station HämtaStation(string stationNamn)
        {
            return databas.HämtaStation(stationNamn);
        }
        public List<Station> HämtaStationer()
        {
            return databas.HämtaStationer();
        }
        public List<Fordon> HämtaFordonPlaceradStation(string stationNamn)
        {
            return databas.HämtaFordonPlaceradStation(stationNamn);
        }
    }
}
