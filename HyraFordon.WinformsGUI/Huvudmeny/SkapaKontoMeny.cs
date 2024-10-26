using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaKontoMeny : Form
    {
        // Egenskaper
        private MenyKontext menyKontext;
        private string accessNivå;
        
        // Konstruktor
        public SkapaKontoMeny(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
        }

        /// <summary>
        /// Klickhändelse för registreringsknappen.
        /// Validerar inmatning från användaren, kontrollerar om mejladressen redan finns,
        /// och registrerar en ny användare (antingen som kund eller administratör) i systemet.
        /// </summary>
        private void registreraButton_Click(object sender, EventArgs e)
        {
            #region "Valideringskontroll"
            string förNamn = KontrolleraInmatning(förNamnText.Text, "Förnamn");
            string efterNamn = KontrolleraInmatning(efterNamnText.Text, "Efternamn");
            string mejlAdress = KontrolleraInmatning(mejlAdressText.Text, "Mejladress");
            string lösenOrd = KontrolleraInmatning(lösenOrdText.Text, "Lösenord");

            // Kontrollera om något av fälten är null (ogiltig inmatning)
            if (förNamn == null || efterNamn == null || mejlAdress == null || lösenOrd == null)
            {
                return; // Avbryt registreringen om inmatningen inte är giltig
            }
            #endregion

            if (lösenOrd == "admin")
            {
                accessNivå = "Administratör";
            }
            else
            {
                accessNivå = "Kund";
            }

            #region "Kontrollera om mejladressen redan finns"
            Användare existerandeAnvändare = menyKontext.användareKontroller.HämtaAnvändare(mejlAdress);
            if (existerandeAnvändare != null)
            {
                MessageBox.Show($"Mejladress: {mejlAdress} finns redan. Vänligen ange en annan mejladress.", "Försök igen");
                return;
            }
            #endregion

            switch (accessNivå)
            {
                case "Kund":
                    {
                        menyKontext.användareKontroller.SkapaKund(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå);
                        MessageBox.Show($"Du kan nu logga in med: {mejlAdress}", "Skapat konto");
                        break;
                    }
                case "Administratör":
                    {
                        menyKontext.användareKontroller.SkapaAdministratör(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå);
                        MessageBox.Show($"Du kan nu logga in med: {mejlAdress}", "Skapat konto");
                        break;
                    }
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
