namespace HyraFordon.WinformsGUI
{
    public partial class StartMeny : Form
    {
        private MenyKontext menyKontext;
        public StartMeny()
        {
            menyKontext = new MenyKontext();
            InitializeComponent();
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
