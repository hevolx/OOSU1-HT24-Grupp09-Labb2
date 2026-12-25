using DataLayer;
using Entities;

namespace BusinessLayer
{
    public class VehicleController
    {
        // Egenskap
        private VehicleRepository vehicleRepository = null;
        
        // Konstruktor
        public VehicleController()
        {
            vehicleRepository = new VehicleRepository();
        }

        /// <summary>
        /// Hämtar en lista över alla fordon genom fordonrepository.
        /// </summary>
        /// <returns>En lista med alla fordon, hämtad från databasen.</returns>
        public List<Vehicle> GetVehicles()
        {
            return vehicleRepository.GetVehicles();
        }
        
        #region "Hämta fordonets typ & status"
        /// <summary>
        /// Hämtar en lista över fordonstyper.
        /// </summary>
        /// <returns>En lista av strängar som representerar typer av fordon</returns>
        public List<string> GetVehicleType()
        {
            return new List<string> { "Elspark", "Elscooter" };
        }
    
        /// <summary>
        /// Hämtar en lista över fordon statusar.
        /// </summary>
        /// <returns>En lista av strängar som representerar statusen av fordon</returns>
        public List<string> GetVehicleStatus()
        {
            return new List<string> { "Tillgänglig", "Laddning", "Trasig" };
        }
        #endregion

        /// <summary>
        /// Tar bort ett fordon från databasen genom att använda fordonets ID.
        /// Metoden fungerar som ett gränssnitt mellan kontroller och repository.
        /// </summary>
        /// <param name="vehicleId">ID för fordonet som ska tas bort.</param>
        public void RemoveVehicle(int vehicleId)
        {
            vehicleRepository.RemoveVehicle(vehicleId);
        }

        /// <summary>
        /// Lägger till ett nytt fordon i databasen genom att använda en ny instans av Fordon.
        /// Metoden fungerar som ett gränssnitt mellan kontroller och fordonRepository.
        /// </summary>
        /// <param name="newVehicle">Det nya fordonet som ska läggas till.</param>
        public void AddVehicle(Vehicle newVehicle)
        {
            vehicleRepository.AddVehicle(newVehicle);
        }

        /// <summary>
        /// Uppdaterar antalet fordon vid varje station.
        /// Metoden fungerar som ett gränssnitt mellan kontroller och fordonRepository.
        /// </summary>
        public void UpdateVehicleCountAtStations()
        {
            vehicleRepository.UpdateVehicleCountAtStations();
        }
    }
}
