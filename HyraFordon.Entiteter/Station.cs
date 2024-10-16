namespace HyraFordon.Entiteter
{
    public class Station
    {
        private Fordon fordon { get; set; }
        private string namn { get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        public Station(string namn, int antalFordon, int antalTillgängligaFordon)
        {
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
            get { return antalFordon; }
        }
        public int AntalTillgängligaFordon
        {
            get { return antalTillgängligaFordon;  }
        }
    }
}
