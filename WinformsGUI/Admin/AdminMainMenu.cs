using Entities;

namespace WinformsGUI
{
    public partial class AdminMainMenu : Form
    {
        // Egenskap
        private MenuContext menuContext;
        
        // Konstruktor
        public AdminMainMenu(MenuContext menuContext)
        {
            this.menuContext = menuContext;
            InitializeComponent();
            UpdateListBox();
        }

        /// <summary>
        /// Klickhändelsen för att lägga till ett nytt fordon.
        /// Öppnar ett fönster för att skapa ett fordon och uppdaterar listan efter att dialogen stängts.
        /// </summary>
        private void addVehicleButton_Click(object sender, EventArgs e)
        {
            CreateVehicle createVehicleForm = new CreateVehicle(menuContext);
            createVehicleForm.ShowDialog();
            UpdateListBox();
        }

        /// <summary>
        /// Klickhändelsen för att ta bort valt fordon. 
        /// Går via kontrollern och därefter uppdaterar gränssnittet.
        /// </summary>
        private void removeVehicleButton_Click(object sender, EventArgs e)
        {
            Vehicle selectedVehicle = vehicleListBox.SelectedItem as Vehicle;

            if (selectedVehicle != null)
            {
                menuContext.vehicleController.RemoveVehicle(selectedVehicle.VehicleId);
                UpdateListBox();
            }
        }

        /// <summary>
        /// Klickhändelsen för att uppdatera valt fordon.
        /// Om ett fordon är valt, öppnas ett fönster för att uppdatera fordonets information.
        /// Om inget fordon är valt, visas ett meddelande för att uppmana användaren att göra ett val.
        /// </summary>
        private void updateVehicleButton_Click(object sender, EventArgs e)
        {
            Vehicle selectedVehicle = vehicleListBox.SelectedItem as Vehicle;

            if (selectedVehicle != null)
            {
                UpdateVehicle updateVehicle = new UpdateVehicle(selectedVehicle, menuContext);
                updateVehicle.ShowDialog();
                UpdateListBox();
            }
            else
            {
                MessageBox.Show("Välj ett fordon att uppdatera."); // Visa meddelande om inget fordon är valt
            }
        }

        /// <summary>
        /// Uppdaterar datakällan för listboxen med den senaste listan av fordon.
        /// Metoden sätter först datakällan till null för att uppdatera listboxens visning,
        /// hämtar sedan den aktuella listan av fordon från kontrollern och sätter den som
        /// datakälla för listboxen.
        /// </summary>
        private void UpdateListBox()
        {
            vehicleListBox.DataSource = null; 
            List<Vehicle> vehicleList = menuContext.vehicleController.GetVehicles(); 
            vehicleListBox.DataSource = vehicleList; 
        }

        /// <summary>
        /// Händelsehanterare för när användaren väljer ett fordon i listboxen.
        /// Uppdaterar valdFordonLabel med den valda fordonets namn.
        /// </summary>
        private void vehicleListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedVehicleLabel.Text = vehicleListBox.Text;
        }
    }
}
