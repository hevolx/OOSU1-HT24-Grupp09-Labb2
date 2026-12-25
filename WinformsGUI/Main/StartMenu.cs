namespace WinformsGUI
{
    public partial class StartMenu : Form
    {
        // Egenskap
        private MenuContext menuContext;
      
        // Konstruktor
        public StartMenu()
        {
            menuContext = new MenuContext();
            InitializeComponent();
        }

        /// <summary>
        /// Klickhändelse för logga in-knappen.
        /// Skapar en instans av logga in-menyn och visar den för användaren.
        /// </summary>
        private void LoginButton_Click(object sender, EventArgs e)
        {
            LoginMenu loginSession = new LoginMenu(menuContext);
            loginSession.Show();
        }

        /// <summary>
        /// Klickhändelse för registrera-knappen.
        /// Skapar en instans av skapa konto-menyn och visar den för användaren.
        /// </summary>
        private void registerAccountButton_Click(object sender, EventArgs e)
        {
            CreateAccountMenu createAccountSession = new CreateAccountMenu(menuContext);
            createAccountSession.Show();
        }
    }
}
