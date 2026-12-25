using Entities;

namespace WinformsGUI
{
    public partial class CustomerMainMenu : Form
    {
        // Egenskaper
        private MenuContext menuContext;
        private string historyText;
        private string personalInfoText;
        public User loggedInUser;

        // Konstruktor
        public CustomerMainMenu(MenuContext menuContext)
        {
            this.menuContext = menuContext;
            loggedInUser = menuContext.session.User;
            personalInfoText = $"Mejladress: {loggedInUser.EmailAddress}\nNamn: {loggedInUser.FirstName} {loggedInUser.LastName}\nAccess: {loggedInUser.AccessLevel}";
            InitializeComponent();
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen visaPersonuppgifterButton. 
        /// Visar användarens personuppgifter om de finns tillgängliga.
        /// </summary>
        private void showPersonalInfoButton_Click(object sender, EventArgs e)
        {

            if (loggedInUser.EmailAddress != null)
            {
                MessageBox.Show(personalInfoText, "Personuppgifter");
            }
            else
            {
                MessageBox.Show("Inga personuppgifter tillgängliga.", "Personuppgifter");
                return;
            }
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen hyraFordonButton. 
        /// Öppnar ett nytt fönster med som visar stationer.
        /// </summary>
        private void rentVehicleButton_Click(object sender, EventArgs e)
        {
            StationMenu StationMenu = new StationMenu(menuContext);
            StationMenu.Show();
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen visaHyreshistorikButton.
        /// Visar hyreshistoriken för den inloggade användaren om splänge den inte är lika med 0.
        /// </summary>
        private void showRentalHistoryButton(object sender, EventArgs e)
        {
            if (loggedInUser.RentalHistory.Count == 0)
            {
                MessageBox.Show("Ingen hyreshistorik tillgänglig.", "Hyreshistorik");
                return;
            }

            historyText = "";
            foreach (Rental rental in loggedInUser.RentalHistory)
            {
                historyText += $"ID: {rental.RentedVehicle.VehicleId} Kostnad: {rental.Cost}kr, Tidsperiod: {rental.StartTime} till {rental.EndTime}\n";
            }
            MessageBox.Show(historyText, "Hyreshistorik");
        }
    }
}
