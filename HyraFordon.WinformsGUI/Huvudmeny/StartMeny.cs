namespace HyraFordon.WinformsGUI
{
    public partial class startMenyForm : Form
    {
        public startMenyForm()
        {
            InitializeComponent();
        }

        private void LoggaInButton_Click(object sender, EventArgs e)
        {
            loggaInMenyForm loggaInSession = new loggaInMenyForm();
            loggaInSession.Show();
        }

        private void registreraKontoButton_Click(object sender, EventArgs e)
        {
            skapaKontoMenyForm skapaKontoSession = new skapaKontoMenyForm();
            skapaKontoSession.Show();
        }
    }
}
