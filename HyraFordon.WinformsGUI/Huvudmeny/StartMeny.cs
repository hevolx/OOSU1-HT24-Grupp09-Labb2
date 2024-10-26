namespace HyraFordon.WinformsGUI
{
    public partial class StartMeny : Form
    {
        // Egenskap
        private MenyKontext menyKontext;
      
        // Konstruktor
        public StartMeny()
        {
            menyKontext = new MenyKontext();
            InitializeComponent();
        }

        /// <summary>
        /// Klickhändelse för logga in-knappen.
        /// Skapar en instans av logga in-menyn och visar den för användaren.
        /// </summary>
        private void LoggaInButton_Click(object sender, EventArgs e)
        {
            LoggaInMeny loggaInSession = new LoggaInMeny(menyKontext);
            loggaInSession.Show();
        }

        /// <summary>
        /// Klickhändelse för registrera-knappen.
        /// Skapar en instans av skapa konto-menyn och visar den för användaren.
        /// </summary>
        private void registreraKontoButton_Click(object sender, EventArgs e)
        {
            SkapaKontoMeny skapaKontoSession = new SkapaKontoMeny(menyKontext);
            skapaKontoSession.Show();
        }
    }
}
