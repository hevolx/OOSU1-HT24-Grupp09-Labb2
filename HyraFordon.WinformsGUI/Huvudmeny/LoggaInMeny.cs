using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class loggaInMenyForm : Form
    {
        private MenyKontext kontext;
        public loggaInMenyForm(MenyKontext kontext)
        {
            InitializeComponent();
            this.kontext = kontext;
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

            kontext.session = kontext.användareKontroller.LoggaIn(mejlAdress, lösenOrd);
            if (kontext.session != null)
            {
                if (kontext.session.användare.AccessNivå == "Administratör")
                {
                    huvudMenyAdminForm adminMeny = new huvudMenyAdminForm(kontext);
                    adminMeny.Show();
                }
                else if (kontext.session.användare.AccessNivå == "Kund")
                {
                    huvudMenyKundForm kundMeny = new huvudMenyKundForm(kontext);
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
