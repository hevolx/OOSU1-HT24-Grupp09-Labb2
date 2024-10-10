namespace HyraFordon.Entiteter
{
    public class Station
    {
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }
        public Station(int antalFordon, int antalTillgängligaFordon)
        {
            this.antalFordon = antalFordon;
            this.antalTillgängligaFordon = antalTillgängligaFordon;
        }
    }
}
