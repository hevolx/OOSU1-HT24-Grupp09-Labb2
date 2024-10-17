namespace HyraFordon.Entiteter
{
    public class Station
    {
        private string stationNamn { get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        private List<Fordon> FordonList { get; set; }
        public Station(string stationNamn, int antalFordon, int antalTillgängligaFordon)
        {
            this.stationNamn = stationNamn;
            this.antalFordon = antalFordon;
            this.antalTillgängligaFordon = antalTillgängligaFordon;
            this.FordonList = new List<Fordon>();
        }
        public string StationNamn
        {
            get { return stationNamn; }
        }

        public int AntalFordon
        {
            get { return FordonList.Count; }
        }

        public int AntalTillgängligaFordon
        {
            get { return FordonList.Count(f => f.Status == "Tillgänglig"); }
        }

        // ToString-metod för att visa stationens information i ListBox
        public override string ToString()
        {
            return $"{stationNamn} (Antal: {antalFordon}, Tillgängliga: {antalTillgängligaFordon})";
        }
    }
}
