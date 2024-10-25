namespace HyraFordon.WinformsGUI
{
    public partial class StartMeny : Form
    {
        private MenyKontext menyKontext;
        public StartMeny()
        {
            InitializeComponent();
            menyKontext = new MenyKontext();
        }

        private void LoggaInButton_Click(object sender, EventArgs e)
        {
            LoggaInMeny loggaInSession = new LoggaInMeny(menyKontext);
            loggaInSession.Show();
        }

        private void registreraKontoButton_Click(object sender, EventArgs e)
        {
            SkapaKontoMeny skapaKontoSession = new SkapaKontoMeny(menyKontext);
            skapaKontoSession.Show();
        }
    }
}
