namespace Entities
{
    public class Vehicle
    {
        // Egenskaper
        private int vehicleId { get; set; }
        private string type { get; set; }
        private int batteryLevel { get; set; }
        private string status { get; set; }
        private Station assignedStation { get; set; }

        // Konstruktor
        public Vehicle(int vehicleId, string type, int batteryLevel, string status, Station assignedStation)
        {
            this.vehicleId = vehicleId;
            this.type = type;
            this.batteryLevel = batteryLevel;
            this.status = status;
            this.assignedStation = assignedStation;
        }
       
        #region "Full properties"
        public int VehicleId
        {
            get { return vehicleId; }
            set { vehicleId = value; }
        }
        public string Type
        {
            get { return type; }
            set { type = value; }
        }
        public int BatteryLevel
        {
            get { return batteryLevel; }
            set { batteryLevel = value; }
        }
        public string Status
        {
            get { return status; }
            set { status = value; }
        }
        public Station AssignedStation
        {
            get { return assignedStation; }
            set { assignedStation = value; }
        }
        #endregion

        /// <summary>
        /// Inkluderar fordonets typ, ID, batterinivå, status och tillhörande station.
        /// </summary>
        /// <returns>En formaterad sträng med information om fordonet.</returns>
        public override string ToString()
        {
            return $"{type} (ID: {vehicleId}, Batterinivå: {batteryLevel}, Status: {status}, Station: {assignedStation.StationName})";
        }
    }
}
