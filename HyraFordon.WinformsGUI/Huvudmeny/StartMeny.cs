namespace HyraFordon.WinformsGUI
{
    public partial class startMenyForm : Form
    {
        private MenyKontext kontext { get; set; }
        public startMenyForm()
        {
            InitializeComponent();
            kontext = new MenyKontext();
        }

        private void LoggaInButton_Click(object sender, EventArgs e)
        {
            loggaInMenyForm loggaInSession = new loggaInMenyForm(kontext);
            loggaInSession.Show();
        }

        private void registreraKontoButton_Click(object sender, EventArgs e)
        {
            skapaKontoMenyForm skapaKontoSession = new skapaKontoMenyForm(kontext);
            skapaKontoSession.Show();
        }
    }
}
