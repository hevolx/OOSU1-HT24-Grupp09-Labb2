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
            Användare befintligAnvändare = kontext.session.användare;


            //if (befintligAnvändare != null && befintligAnvändare.VerifieraLösenord(lösenOrd))
            //{
            //    // Hämta personuppgifterna och koppla till användaren
            //    Person person = kontext.personKontroller.HämtaPerson(mejlAdress);
            //    befintligAnvändare.Person = person; // Koppla person till användaren
            //    new Session(befintligAnvändare);
            if (befintligAnvändare == null)
            {
                MessageBox.Show("Kontrollera mejladressen och lösenordet.", "Inloggningen misslyckades");
                return;
            }

            Person person = kontext.personKontroller.HämtaPerson(mejlAdress);
            if (person == null)
            {
                MessageBox.Show("Kunde inte hämta personuppgifter.", "Inloggningen misslyckades");
                return;
            }

            // Koppla person till användaren
            befintligAnvändare.person = person;


            if (lösenOrd == "admin")
            {
                befintligAnvändare.AccessNivå = "Administratör";
            }
            else { befintligAnvändare.AccessNivå = "Kund"; }

            switch (befintligAnvändare.AccessNivå)
            {
                case "Administratör":
                    {
                        huvudMenyAdminForm adminMeny = new huvudMenyAdminForm(kontext);
                        adminMeny.Show();
                        break;
                    }
                default:
                    {
                        huvudMenyKundForm kundMeny = new huvudMenyKundForm(kontext);
                        kundMeny.Show();
                        break;
                    }
            }
            //else
            //{
            //    MessageBox.Show("Kontrollera mejladressen och lösenordet.", "Inloggningen misslyckades");
            //}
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
