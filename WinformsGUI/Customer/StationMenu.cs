using Entities;

namespace WinformsGUI
{
    public partial class StationMenu : Form
    {
        // Egenskap
        private MenuContext menuContext;
        
        // Konstruktor
        public StationMenu(MenuContext menuContext)
        {
            this.menuContext = menuContext;
            InitializeComponent();
            ShowStationList();
        }

        /// <summary>
        /// Visar listan över stationer i listBoxStation-kontrollen.
        /// </summary>
        private void ShowStationList()
        {
            listBoxStation.Items.Clear(); 
            menuContext.vehicleController.UpdateVehicleCountAtStations();           
            List<Station> stationList = menuContext.stationController.GetStations();          
            foreach (var station in stationList)
            {
                listBoxStation.Items.Add(station); 
            }
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen btnVisaFordon. 
        /// Visar en meny med fordon för den valda stationen.
        /// </summary>
        private void btnShowVehicles_Click(object sender, EventArgs e)
        {
            if (listBoxStation.SelectedItem != null)
            {
                Station selectedStation = listBoxStation.SelectedItem as Station; 
                VehicleMenu vehicleMenu = new VehicleMenu(selectedStation, menuContext); 
                vehicleMenu.Show();
            }
            else
            {
                MessageBox.Show("Vänligen välj en station.");
            }
        }
    }
}
