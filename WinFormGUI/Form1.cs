using HyraFordon.Affärslager;
using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace WinFormGUI
{
    public partial class Form1 : Form
    {
        //Instansiera AnvändarereKontroller
        private AnvändareKontroller användareKontroller = new AnvändareKontroller();
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        ///När användaren klickar på Logga så skapas en instans av "LoggaIn formen", där användaren
        ///kommer att mata in värden.
        ///
        /// </summary>

        private void btnLoggaIn_Click(object sender, EventArgs e)
        {
            LoggaIn loggain = new LoggaIn();
            loggain.Show();
        }

        private void btnSkapaKonto_Click(object sender, EventArgs e)
        {
            SkapaKonto skapakonto = new SkapaKonto();
            skapakonto.Show();
        }

    }
}
