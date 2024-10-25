using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class LoggaInMeny : Form
    {
        private MenyKontext menyKontext;
        public LoggaInMeny(MenyKontext menyKontext)
        {
            InitializeComponent();
            this.menyKontext = menyKontext;
        }

        private void loggaInButton_Click(object sender, EventArgs e)
        {
            #region "Inmatning kontroller"
            string mejlAdress = KontrolleraInmatning(mejlAdressText.Text, "Mejladress");
            string lösenOrd = KontrolleraInmatning(lösenOrdText.Text, "Lösenord");

            if (mejlAdress == null || lösenOrd == null)
            {
                return;
            }
            #endregion

            menyKontext.session = menyKontext.användareKontroller.LoggaIn(mejlAdress, lösenOrd);
            if (menyKontext.session != null)
            {
                if (menyKontext.session.Användare.AccessNivå == "Administratör")
                {
                    HuvudMenyAdmin adminMeny = new HuvudMenyAdmin(menyKontext);
                    adminMeny.Show();
                }
                else if (menyKontext.session.Användare.AccessNivå == "Kund")
                {
                    HuvudMenyKund kundMeny = new HuvudMenyKund(menyKontext);
                    kundMeny.Show();
                }
            }
            else
            {
                MessageBox.Show("Ogiltig e-postadress eller lösenord.");
            }
        }
        private string KontrolleraInmatning(string inmatning, string fältNamn)
        {
            while (string.IsNullOrWhiteSpace(inmatning))
            {
                MessageBox.Show($"{fältNamn} får inte vara tomt. Försök igen.", "Fel");
                return null;
            }
            return inmatning;
        }
    }
}
