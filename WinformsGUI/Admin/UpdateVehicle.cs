using Entities;

namespace WinformsGUI
{
    public partial class UpdateVehicle : Form
    {
        // Egenskaper
        private Vehicle vehicle;
        private MenuContext menuContext;
        
        // Konstruktor
        public UpdateVehicle(Vehicle vehicle, MenuContext menuContext)
        {
            this.vehicle = vehicle;
            this.menuContext = menuContext;
            InitializeComponent();

            GetTypeComboBox();
            GetBatteryTextBox();
            GetStatusComboBox();
            GetStationComboBox();
        }

        /// <summary>
        /// Hämtar en lista över stationer genom att anropa stationkontrollern.
        /// Denna metod fungerar som ett gränssnitt mellan den aktuella klassen och stationkontrollern.
        /// </summary>
        /// <returns>En lista med stationer.</returns>
        public List<Station> GetStations()
        {
            return menuContext.stationController.GetStations();
        }

        /// <summary>
        /// Hämta fordonstyper från fordonKontroller och lägger det i typComboBox
        /// </summary>
        private void GetTypeComboBox()
        {
            typeComboBox.DataSource = menuContext.vehicleController.GetVehicleType();
        }

        /// <summary>
        /// Hämtar batterinivån från det aktuella fordonet och uppdaterar batteriNivåTextBox med värdet.
        /// </summary>
        private void GetBatteryTextBox()
        {
            batteryLevelTextBox.Text = vehicle.BatteryLevel.ToString();
        }

        /// <summary>
        /// Hämta fordonsstatusar från fordonKontroller och lägger det i statusComboBox
        /// </summary>
        private void GetStatusComboBox()
        {
            statusComboBox.DataSource = menuContext.vehicleController.GetVehicleStatus();
        }

        /// <summary>
        /// Hämtar en lista över stationer och ställer in den som datakälla för stationComboBox.
        /// Denna metod sätter också vilket fält som ska visas och vilket som ska användas som värde.
        /// </summary>
        private void GetStationComboBox()
        {
            stationComboBox.DataSource = GetStations();
            stationComboBox.DisplayMember = "stationNamn"; 
            stationComboBox.ValueMember = "stationNamn"; 
        }

        /// <summary>
        /// Klickhändelsen för att uppdatera egenskaperna hos det valda fordonet.
        /// Den hämtar data från formulärelement och uppdaterar fordonets typ, batterinivå, status och tillhörande station.
        /// </summary>
        private void updateVehicleButton_Click(object sender, EventArgs e)
        {
            vehicle.Type = typeComboBox.Text;
            vehicle.BatteryLevel = int.Parse(batteryLevelTextBox.Text);
            vehicle.Status = statusComboBox.SelectedItem.ToString();
            vehicle.AssignedStation = stationComboBox.SelectedItem as Station; 

            MessageBox.Show($"Fordon har uppdaterats: {vehicle.ToString()}");
        }
    }
}
