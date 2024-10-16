namespace HyraFordon.Entiteter
{
    public class Station
    {
        private List<Fordon> fordonPåStation { get; set; }
        private string namn { get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        public Station(string namn, int antalFordon, int antalTillgängligaFordon)
        {
            this.fordonPåStation = fordonPåStation;
            this.namn = namn;
            this.antalFordon = antalFordon;
            this.antalTillgängligaFordon = antalTillgängligaFordon;
        }
        public string Namn
        {
            get { return namn; }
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
