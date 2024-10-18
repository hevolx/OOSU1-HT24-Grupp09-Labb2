namespace HyraFordon.Entiteter
{
    public class Station
    {
        private string stationNamn { get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        private List<Fordon> fordonList { get; set; }
        public Station(string stationNamn)
        {
            this.stationNamn = stationNamn;
            //this.antalFordon = antalFordon;
            //this.antalTillgängligaFordon = antalTillgängligaFordon;
            this.fordonList = new List<Fordon>();
        }
        //public List<Fordon> FordonList
        //{
        //    get { return fordonList; }
        //    set { fordonList = value; }
        //}
        public string StationNamn
        {
            get { return stationNamn; }
            set { stationNamn = value; }
        }
        public List<Fordon> FordonList
        {
            get { return fordonList; }
            set { fordonList = value; }
        }
        public int AntalFordon
        {
            get { return antalFordon; }
            set { antalFordon = value; }
        }

        public int AntalTillgängligaFordon
        {
            get { return antalTillgängligaFordon; }
            set { antalTillgängligaFordon = value; }
        }
        public void LäggTillFordon(Fordon nyttFordon)
        {
            fordonList.Add(nyttFordon);
        }
        // ToString-metod för att visa stationens information i ListBox
        public override string ToString()
        {
            return $"{stationNamn} (Antal: {AntalFordon}, Tillgängliga: {AntalTillgängligaFordon})";
        }
    }
}
