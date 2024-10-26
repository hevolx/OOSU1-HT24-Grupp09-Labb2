namespace HyraFordon.Entiteter
{
    public class Fordon
    {
        // Egenskaper
        private int fordonID { get; set; }
        private string typ { get; set; }
        private int batteriNivå { get; set; }
        private string status { get; set; }
        private Station tillhörStation { get; set; }

        // Konstruktor
        public Fordon(int fordonID, string typ, int batteriNivå, string status, Station tillhörStation)
        {
            this.fordonID = fordonID;
            this.typ = typ;
            this.batteriNivå = batteriNivå;
            this.status = status;
            this.tillhörStation = tillhörStation;
        }
       
        #region "Full properties"
        public int FordonID
        {
            get { return fordonID; }
            set { fordonID = value; }
        }
        public string Typ
        {
            get { return typ; }
            set { typ = value; }
        }
        public int Batterinivå
        {
            get { return batteriNivå; }
            set { batteriNivå = value; }
        }
        public string Status
        {
            get { return status; }
            set { status = value; }
        }
        public Station TillhörStation
        {
            get { return tillhörStation; }
            set { tillhörStation = value; }
        }
        #endregion

        /// <summary>
        /// Inkluderar fordonets typ, ID, batterinivå, status och tillhörande station.
        /// </summary>
        /// <returns>En formaterad sträng med information om fordonet.</returns>
        public override string ToString()
        {
            return $"{typ} (ID: {fordonID}, Batterinivå: {batteriNivå}, Status: {status}, Station: {tillhörStation.StationNamn})";
        }
    }
}
