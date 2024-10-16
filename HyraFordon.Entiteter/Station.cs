namespace HyraFordon.Entiteter
{
    public class Station
    {
        public string stationNamn {  get; set; }
        private int antalFordon { get; set; }
        private int antalTillgängligaFordon { get; set; }

        private List<Fordon> fordonLista;
        public Station(string stationNamn, int antalFordon, int antalTillgängligaFordon, List<Fordon> fordonLista)
        {
            this.stationNamn = stationNamn;
            this.antalFordon = antalFordon;
            this.antalTillgängligaFordon = antalTillgängligaFordon;
            this.fordonLista = fordonLista;
            fordonLista = new List<Fordon>();
        }
        public Fordon HämtaTillgängligtFordon()
        {
            return fordonLista.FirstOrDefault(f => f.ÄrTillgängligt);
        }

        public void LäggTillFordon(Fordon fordon)
        {
            fordonLista.Add(fordon);
        }
    }
}
