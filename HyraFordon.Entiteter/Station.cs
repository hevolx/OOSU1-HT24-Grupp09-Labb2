namespace HyraFordon.Entiteter
{
    public class Station
    {
        public string stationNamn {  get; set; }
        public int antalFordon { get; set; }
        public int antalTillgängligaFordon { get; set; }
        public List<Fordon> FordonList { get; set; }
        public Station(string stationNamn, int antalFordon, int antalTillgängligaFordon)
        {
            this.stationNamn = stationNamn;
            this.antalFordon = antalFordon;
            this.antalTillgängligaFordon = antalTillgängligaFordon;
            this.FordonList = new List<Fordon>();
        }

        
    }
}
