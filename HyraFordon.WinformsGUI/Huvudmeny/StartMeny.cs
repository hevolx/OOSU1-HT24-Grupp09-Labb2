namespace HyraFordon.WinformsGUI
{
    public partial class startMenyForm : Form
    {
        private MenyKontext menyKontext { get; set; }
        public startMenyForm()
        {
            InitializeComponent();
            menyKontext = new MenyKontext();
        }

        private void LoggaInButton_Click(object sender, EventArgs e)
        {
            loggaInMenyForm loggaInSession = new loggaInMenyForm(menyKontext);
            loggaInSession.Show();
        }

        private void registreraKontoButton_Click(object sender, EventArgs e)
        {
            skapaKontoMenyForm skapaKontoSession = new skapaKontoMenyForm(menyKontext);
            skapaKontoSession.Show();
        }
    }
}
