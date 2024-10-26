namespace HyraFordon.WinformsGUI
{
    public partial class LoggaInMeny : Form
    {
        // Egenskap
        private MenyKontext menyKontext;

        // Konstruktor
        public LoggaInMeny(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
        }

        /// <summary>
        /// Klickhändelsen för att hantera användarinloggning.
        /// Den kontrollerar inmatningen av mejladress och lösenord, och loggar in användaren 
        /// genom att anropa kontrollern. Beroende på användarens accessnivå visas antingen
        /// administratörs- eller kundmenyn.
        /// </summary>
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

        /// <summary>
        /// Kontrollerar att inmatningen inte är tom eller innehåller mellanslag.
        /// Visar ett felmeddelande om inmatningen är ogiltig och returnerar null.
        /// </summary>
        /// <param name="inmatning">Strängen som ska kontrolleras.</param>
        /// <param name="fältNamn">Namnet på fältet som används i felmeddelandet.</param>
        /// <returns>Den giltiga inmatningen om den inte är tom; annars null.</returns>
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
