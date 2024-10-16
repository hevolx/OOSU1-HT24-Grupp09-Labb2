namespace HyraFordon.Entiteter
{
    public class Station
    {
        private List<Fordon> fordonPåStation { get; set; }
        private string stationNamn { get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        public Station(string stationNamn, int antalFordon, int antalTillgängligaFordon)
        {
            this.fordonPåStation = new List<Fordon>();
            this.stationNamn = stationNamn;
            this.antalFordon = antalFordon;
            this.antalTillgängligaFordon = antalTillgängligaFordon;
        }
        public string StationNamn
        {
            get { return stationNamn; }
        }
        public int AntalFordon
        {
            get { return fordonPåStation.Count; }
        }
        public int AntalTillgängligaFordon
        {
            get { return fordonPåStation.Count(f => f.Status == "Tillgänglig"); } // Returnerar antalet tillgängliga fordon
        }
        //public List<Fordon> FordonPåStation
        //{
        //    get { return fordonPåStation; }
        //}
    }
}
