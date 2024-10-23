using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class loggaInMenyForm : Form
    {
        private PersonKontroller personKontroller { get; set; }
        public loggaInMenyForm()
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();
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

            Användare befintligAnvändare = personKontroller.HämtaAnvändare(mejlAdress);

            if (befintligAnvändare != null && befintligAnvändare.VerifieraLösenord(lösenOrd))
            {
                // Hämta personuppgifterna och koppla till användaren
                Person person = personKontroller.HämtaPerson(mejlAdress);
                befintligAnvändare.Person = person; // Koppla person till användaren
                new Session(befintligAnvändare);
                if (lösenOrd == "admin")
                {
                    befintligAnvändare.AccessNivå = "Administratör";
                }
                else { befintligAnvändare.AccessNivå = "Kund"; }

                switch (lösenOrd)
                {
                    case "admin":
                        {
                            huvudMenyAdminForm adminMeny = new huvudMenyAdminForm($"{mejlAdress}", befintligAnvändare);
                            adminMeny.Show();
                            break;
                        }
                    default:
                        {
                            huvudMenyKundForm kundMeny = new huvudMenyKundForm($"{mejlAdress}", befintligAnvändare);
                            kundMeny.Show();
                            break;
                        }
                }
            }
            else
            {
                MessageBox.Show("Kontrollera mejladressen och lösenordet.", "Inloggningen misslyckades");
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
