namespace HyraFordon.Entiteter
{
    public class Station
    {
        // Egenskaper
        private string stationNamn { get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        private List<Fordon> fordonList { get; set; }
        
        // Konstruktor
        public Station(string stationNamn)
        {
            this.stationNamn = stationNamn;
            fordonList = new List<Fordon>();
        }
        #region "Full properties"
        public string StationNamn
        {
            get { return stationNamn; }
            set { stationNamn = value; }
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
        #endregion

        /// <summary>
        /// En representation av stationen, inklusive namn, antal fordon och tillgängliga fordon.
        /// </summary>
        /// <returns>En formaterad sträng med information om stationen.</returns>
        public override string ToString()
        {
            return $"{StationNamn} (Antal: {AntalFordon}, Tillgängliga: {AntalTillgängligaFordon})";
        }
    }
}
