using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class skapaKontoMenyForm : Form
    {
        private MenyKontext kontext;
        private string accessNivå { get; set; }
        public skapaKontoMenyForm(MenyKontext kontext)
        {
            InitializeComponent();
            this.kontext = kontext;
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
            Användare existerandeAnvändare = kontext.användareKontroller.HämtaAnvändare(mejlAdress);
            if (existerandeAnvändare != null)
            {
                MessageBox.Show($"Mejladress: {mejlAdress} finns redan. Vänligen ange en annan mejladress.");
                return;
            }
            #endregion

            // Skapa ny användare om mejladressen inte finns
            //Användare nyAnvändare = new Användare(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå);
            switch (accessNivå)
            {
                case "Kund":
                    {
                        kontext.användareKontroller.SkapaKund(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå);
                        MessageBox.Show($"Du kan nu logga in med: {mejlAdress}", "Skapat konto");
                        break;
                    }
                case "Administratör":
                    {
                        kontext.användareKontroller.SkapaAdministratör(mejlAdress, lösenOrd, förNamn, efterNamn, accessNivå);
                        MessageBox.Show($"Du kan nu logga in med: {mejlAdress}", "Skapat konto");
                        break;
                    }
            }
        }
        private string KontrolleraInmatning(string inmatning, string fältNamn)
        {
            // Kontrollera om inmatningen är tom eller innehåller endast vita tecken
            while (string.IsNullOrWhiteSpace(inmatning))
            {
                MessageBox.Show($"{fältNamn} får inte vara tomt. Försök igen.", "Fel");
                return null; // Returnera null för ogiltig inmatning
            }
            return inmatning; // Returnera det giltiga inmatade värdet
        }
    }
}
