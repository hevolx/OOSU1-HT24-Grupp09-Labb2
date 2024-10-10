namespace HyraFordon.Entiteter
{
    public class Fordon
    {
        private int fordonId { get; set; }
        private string typ { get; set; }
        private int batteriNivå { get; set; }
        private string status { get; set; }
        public Fordon(int fordonId, string typ, int batteriNivå, string status)
        {
            this.fordonId = fordonId;
            this.typ = typ;
            this.batteriNivå = batteriNivå;
            this.status = status;
        }
    }
}
