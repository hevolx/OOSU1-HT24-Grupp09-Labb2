using Entities;

namespace DataLayer
{
    public class VehicleRepository
    {
        private Database database;

        public VehicleRepository()
        {
            database = Database.Instance;
        }
        
        /// <summary>
        /// Hämtar en lista över alla fordon från databasen.
        /// </summary>
        /// <returns>En lista med alla fordon i databasen.</returns>
        public List<Vehicle> GetVehicles()
        {
            return database.GetVehicles();
        }
        
        /// <summary>
        /// Tar bort ett fordon från databasen baserat på fordonets ID.
        /// </summary>
        /// <param name="vehicleId">ID för fordonet som ska tas bort.</param>
        public void RemoveVehicle(int vehicleId)
        {
            database.RemoveVehicle(vehicleId);
        }
        
        /// <summary>
        /// Lägger till ett nytt fordon i databasen.
        /// </summary>
        /// <param name="newVehicle">Det nya fordonet som ska läggas till i databasen.</param>
        public void AddVehicle(Vehicle newVehicle)
        {
            database.AddVehicle(newVehicle);
        }

        /// <summary>
        /// Uppdaterar antalet fordon vid varje station baserat på aktuell status och tillgänglighet.
        /// </summary>
        public void UpdateVehicleCountAtStations()
        {
            database.UpdateVehicleCountAtStations();
        }
    }
}
