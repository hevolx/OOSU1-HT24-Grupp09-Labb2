namespace Entities
{
    public class Station
    {
        // Egenskaper
        private string stationName { get; set; }
        private int vehicleCount { get; set; }
        private int availableVehicleCount { get; set; }
        private List<Vehicle> vehicles { get; set; }
        
        // Konstruktor
        public Station(string stationName)
        {
            this.stationName = stationName;
            vehicles = new List<Vehicle>();
        }
        #region "Full properties"
        public string StationName
        {
            get { return stationName; }
            set { stationName = value; }
        }
        public int VehicleCount
        {
            get { return vehicleCount; }
            set { vehicleCount = value; }
        }
        public int AvailableVehicleCount
        {
            get { return availableVehicleCount; }
            set { availableVehicleCount = value; }
        }
        #endregion

        /// <summary>
        /// En representation av stationen, inklusive namn, antal fordon och tillgängliga fordon.
        /// </summary>
        /// <returns>En formaterad sträng med information om stationen.</returns>
        public override string ToString()
        {
            return $"{StationName} (Antal: {VehicleCount}, Tillgängliga: {AvailableVehicleCount})";
        }
    }
}
