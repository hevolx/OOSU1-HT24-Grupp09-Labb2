using Entities;

namespace WinformsGUI
{
    public partial class CreateAccountMenu : Form
    {
        // Egenskaper
        private MenuContext menuContext;
        private string accessLevel;
        
        // Konstruktor
        public CreateAccountMenu(MenuContext menuContext)
        {
            this.menuContext = menuContext;
            InitializeComponent();
        }

        /// <summary>
        /// Klickhändelse för registreringsknappen.
        /// Validerar inmatning från användaren, kontrollerar om mejladressen redan finns,
        /// och registrerar en ny användare (antingen som kund eller administratör) i systemet.
        /// </summary>
        private void registerButton_Click(object sender, EventArgs e)
        {
            #region "Valideringskontroll"
            string firstName = ValidateInput(firstNameText.Text, "Förnamn");
            string lastName = ValidateInput(lastNameText.Text, "Efternamn");
            string emailAddress = ValidateInput(emailAddressText.Text, "Mejladress");
            string password = ValidateInput(passwordText.Text, "Lösenord");

            // Kontrollera om något av fälten är null (ogiltig inmatning)
            if (firstName == null || lastName == null || emailAddress == null || password == null)
            {
                return; // Avbryt registreringen om inmatningen inte är giltig
            }
            #endregion

            if (password == "admin")
            {
                accessLevel = "Administratör";
            }
            else
            {
                accessLevel = "Kund";
            }

            #region "Kontrollera om mejladressen redan finns"
            User existingUser = menuContext.userController.GetUser(emailAddress);
            if (existingUser != null)
            {
                MessageBox.Show($"Mejladress: {emailAddress} finns redan. Vänligen ange en annan mejladress.", "Försök igen");
                return;
            }
            #endregion

            switch (accessLevel)
            {
                case "Kund":
                    {
                        menuContext.userController.CreateCustomer(emailAddress, password, firstName, lastName, accessLevel);
                        MessageBox.Show($"Du kan nu logga in med: {emailAddress}", "Skapat konto");
                        break;
                    }
                case "Administratör":
                    {
                        menuContext.userController.CreateAdministrator(emailAddress, password, firstName, lastName, accessLevel);
                        MessageBox.Show($"Du kan nu logga in med: {emailAddress}", "Skapat konto");
                        break;
                    }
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
