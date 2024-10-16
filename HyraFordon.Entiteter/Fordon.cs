namespace HyraFordon.Entiteter
{
    public class Fordon
    {
        private int fordonID { get; set; }
        private string typ { get; set; }
        private int batteriNivå { get; set; }
        private string status { get; set; }
        private Station placeradStation { get; set; }
        public Fordon(int fordonID, string typ, int batteriNivå, string status, Station placeradStation)
        {
            this.placeradStation = placeradStation;
            this.fordonID = fordonID;
            this.typ = typ;
            this.batteriNivå = batteriNivå;
            this.status = status;
        }
        public int FordonID
        {
            get { return fordonID; }
            set { fordonID = value; }
        }
        public string Status
        {
            get { return status; }
        }
        public Station PlaceradStation
        {
            get { return placeradStation; }
        }
    }
}
