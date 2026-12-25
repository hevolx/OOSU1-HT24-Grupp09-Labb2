using BusinessLayer;
using Entities;

namespace WinformsGUI
{
    public partial class CreateVehicle : Form
    {
        // Egenskap
        private MenuContext menuContext;
        
        // Konstruktor
        public CreateVehicle(MenuContext menuContext)
        {
            this.menuContext = menuContext;
            InitializeComponent();
            GetTypeComboBox();
            GetStatusComboBox();
            GetStationComboBox();
        }

        /// <summary>
        /// Hämtar en lista över stationer via databasen.
        /// Denna metod fungerar som ett gränssnitt mellan den aktuella klassen och stationkontrollern.
        /// </summary>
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
        /// Klickhändelsen för att lägga till ett nytt fordon.
        /// Samlar in information från användarens inmatning och validerar batterinivån innan ett nytt fordon läggs till.
        /// </summary>
        private void addVehicleButton_Click(object sender, EventArgs e)
        {
            string type = typeComboBox.SelectedItem.ToString();
            string status = statusComboBox.SelectedItem.ToString();
            Station assignedStation = stationComboBox.SelectedItem as Station;
            int batteryLevel;
            bool isBatteryLevelValid = int.TryParse(batteryLevelTextBox.Text, out batteryLevel);

            if (!isBatteryLevelValid || batteryLevel < 0 || batteryLevel > 100)
            {
                MessageBox.Show("Skriv in en batterinivå som är mellan 0 och 100.", "Försök igen");
                return;
            }

            Vehicle newVehicle = new Vehicle(0, type, batteryLevel, status, assignedStation);

            VehicleController vehicleController = new VehicleController();
            vehicleController.AddVehicle(newVehicle);

            MessageBox.Show($"Fordon har skapats: {newVehicle.ToString()}");
        }
    }
}
