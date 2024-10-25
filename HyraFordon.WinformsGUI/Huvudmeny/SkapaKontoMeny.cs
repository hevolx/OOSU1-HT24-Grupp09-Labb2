using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaKontoMeny : Form
    {
        private MenyKontext menyKontext;
        private string accessNivå { get; set; }
        public SkapaKontoMeny(MenyKontext menyKontext)
        {
            InitializeComponent();
            this.menyKontext = menyKontext;
        }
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
