using Entities;

namespace WinformsGUI
{
    public partial class VehicleMenu : Form
    {
        // Egenskaper
        private MenuContext menuContext;
        private Station station;
        private Rental currentRental;

        // Konstruktor
        public VehicleMenu(Station station, MenuContext menuContext)
        {
            this.station = station;
            this.menuContext = menuContext;
            InitializeComponent();
            ShowVehicleList();
        }

        /// <summary>
        /// Visar listan över fordon som är placerade på en specifik station 
        /// i listBoxFordon-kontrollen.
        /// </summary>
        private void ShowVehicleList()
        {
            listBoxVehicles.Items.Clear();  
            List<Vehicle> vehicleList = menuContext.stationController.GetVehiclesAtStation(station.StationName);
            foreach (Vehicle vehicle in vehicleList)
            {
                listBoxVehicles.Items.Add(vehicle); 
            }
        }
        #region "Button hyr fordon"
        /// <summary>
        /// Hanterar klickhändelsen för knappen hyrButton. 
        /// Startar en hyra för det valda fordonet om det är tillgängligt.
        /// </summary>
        private void rentButton_Click(object sender, EventArgs e)
        {
            if (listBoxVehicles.SelectedItem != null)
            {
                Vehicle selectedVehicle = listBoxVehicles.SelectedItem as Vehicle; // Nu kan vi kasta till Fordon

                if (selectedVehicle.Status == "Tillgänglig")
                {
                    currentRental = new Rental(selectedVehicle);
                    selectedVehicle.Status = "Upptagen";
                    MessageBox.Show("Hyran har börjat!");
                }
                else
                {
                    MessageBox.Show("Fordonet är inte tillgängligt.", "Fel");
                }
            }
            else
            {
                MessageBox.Show("Vänligen välj ett fordon.", "Försök igen");
            }
        }
        #endregion

        #region "Button Avsluta hyrning"
        /// <summary>
        /// Hanterar klickhändelsen för knappen avslutaHyrningButton. 
        /// Avslutar den pågående hyran om en aktiv hyra finns.
        /// </summary>
        private void endRentalButton_Click(object sender, EventArgs e)
        {
            if (currentRental == null)
            {
                MessageBox.Show("Ingen aktiv hyra att avsluta.", "Fel");
                return;
            }
            
            currentRental.EndRental();
            MessageBox.Show($"Hyra avslutad! Kostnad: {currentRental.Cost} kr");
            menuContext.session.User.AddRentalHistory(currentRental);       
            currentRental = null;
        }
        #endregion
    }
}
