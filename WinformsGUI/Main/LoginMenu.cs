namespace WinformsGUI
{
    public partial class LoginMenu : Form
    {
        // Egenskap
        private MenuContext menuContext;

        // Konstruktor
        public LoginMenu(MenuContext menuContext)
        {
            this.menuContext = menuContext;
            InitializeComponent();
        }

        /// <summary>
        /// Klickhändelsen för att hantera användarinloggning.
        /// Den kontrollerar inmatningen av mejladress och lösenord, och loggar in användaren 
        /// genom att anropa kontrollern. Beroende på användarens accessnivå visas antingen
        /// administratörs- eller kundmenyn.
        /// </summary>
        private void loginButton_Click(object sender, EventArgs e)
        {
            #region "Inmatning kontroller"
            string emailAddress = ValidateInput(emailAddressText.Text, "Mejladress");
            string password = ValidateInput(passwordText.Text, "Lösenord");

            if (emailAddress == null || password == null)
            {
                return;
            }
            #endregion

            menuContext.session = menuContext.userController.Login(emailAddress, password);
            if (menuContext.session != null)
            {
                if (menuContext.session.User.AccessLevel == "Administratör")
                {
                    AdminMainMenu adminMenu = new AdminMainMenu(menuContext);
                    adminMenu.Show();
                }
                else if (menuContext.session.User.AccessLevel == "Kund")
                {
                    CustomerMainMenu customerMenu = new CustomerMainMenu(menuContext);
                    customerMenu.Show();
                }
            }
            else
            {
                MessageBox.Show("Ogiltig e-postadress eller lösenord.");
            }
        }

        /// <summary>
        /// Kontrollerar att inmatningen inte är tom eller innehåller mellanslag.
        /// Visar ett felmeddelande om inmatningen är ogiltig och returnerar null.
        /// </summary>
        /// <param name="input">Strängen som ska kontrolleras.</param>
        /// <param name="fieldName">Namnet på fältet som används i felmeddelandet.</param>
        /// <returns>Den giltiga inmatningen om den inte är tom; annars null.</returns>
        private string ValidateInput(string input, string fieldName)
        {
            while (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show($"{fieldName} får inte vara tomt. Försök igen.", "Fel");
                return null;
            }
            return input;
        }
    }
}
