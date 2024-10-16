namespace HyraFordon.Entiteter
{
    public class Fordon
    {
        public int fordonId { get; set; }
        private string typ { get; set; }
        private int batteriNivå { get; set; }
        private string status { get; set; }
        public bool ÄrTillgängligt {  get; set; }
        private Station plats { get; set; }
        public Fordon(int fordonId, string typ, int batteriNivå, string status, Station plats)
        {
            this.fordonId = fordonId;
            this.typ = typ;
            this.batteriNivå = batteriNivå;
            this.status = status;
            this.plats = plats;
        }
        public Fordon(int fordonID, Station plats) 
        {
            this.fordonId = fordonID;
            this.plats = plats;
            ÄrTillgängligt = true;
        }
        public void UppdateraStatus(bool tillgängligt)
        {
            ÄrTillgängligt = tillgängligt;
        }
    }
}
