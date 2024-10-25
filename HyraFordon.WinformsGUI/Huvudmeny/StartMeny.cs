namespace HyraFordon.WinformsGUI
{
    public partial class StartMeny : Form
    {
        public StartMeny()
        {
            InitializeComponent();
        }

        private void LoggaInButton_Click(object sender, EventArgs e)
        {
            LoggaInMeny loggaInSession = new LoggaInMeny();
            loggaInSession.Show();
        }

        private void registreraKontoButton_Click(object sender, EventArgs e)
        {
            SkapaKontoMeny skapaKontoSession = new SkapaKontoMeny();
            skapaKontoSession.Show();
        }
    }
}
