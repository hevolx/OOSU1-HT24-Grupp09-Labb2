namespace Entities
{
    public class Rental
    {
        // Egenskaper
        private DateTime startTime { get; set; }
        private DateTime endTime { get; set; }
        private int cost { get; set; }
        private Vehicle rentedVehicle { get; set; }

        // Konstruktor
        public Rental(Vehicle rentedVehicle)
        {
            this.rentedVehicle = rentedVehicle;
            startTime = DateTime.Now;
            cost = 0; // Initieras till 0, uppdateras vid avslut
        }

        #region "Properties"
        public DateTime StartTime
        {
            get { return startTime; }
        }
        public DateTime EndTime
        {
            get { return endTime; }
        }
        public int Cost
        {
            get { return cost; }
        }
        public Vehicle RentedVehicle
        {
            get { return rentedVehicle; }
        }
        #endregion

        #region "Metoder"
        /// <summary>
        /// Avslutar hyresperioden genom att sätta sluttid, beräkna kostnaden,
        /// och uppdatera statusen för det hyrda fordonet.
        /// </summary>
        public void EndRental()
        {
            endTime = DateTime.Now;
            CalculateCost();
            UpdateVehicleStatus();
        }

        /// <summary>
        /// Beräknar kostnaden för hyran baserat på hyrestiden.
        /// Kostnaden beräknas som antalet sekunder multiplicerat med 10.
        /// </summary>
        private void CalculateCost()
        {
            double rentalDuration = (endTime - startTime).TotalSeconds;
            cost = Convert.ToInt32(rentalDuration);
            cost *= 10;
        }

        /// <summary>
        /// Uppdaterar statusen för det hyrda fordonet till "Tillgänglig".
        /// </summary>
        private void UpdateVehicleStatus()
        {
            rentedVehicle.Status = "Tillgänglig";
        }
        #endregion
    }
}
