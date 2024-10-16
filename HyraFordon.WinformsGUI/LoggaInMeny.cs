using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class loggaInMenyForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public loggaInMenyForm()
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();
        }

        private void loggaInButton_Click(object sender, EventArgs e)
        {

            Användare användare = personKontroller.HämtaAnvändare(mejlAdressText.Text);

            if (användare != null && användare.VerifieraLösenord(lösenOrdText.Text))
            {
                // Hämta personuppgifterna och koppla till användaren
                Person person = personKontroller.HämtaPerson(mejlAdressText.Text);
                användare.person = person; // Koppla person till användaren

                if (lösenOrdText.Text == "admin")
                {
                    användare.AccessNivå = "Administratör";
                }
                else { användare.AccessNivå = "Kund"; }
                // Gör hämta metod för att hämta objektet.
                switch (lösenOrdText.Text)
                {
                    case "admin":
                        {
                            huvudMenyAdminForm adminMeny = new huvudMenyAdminForm($"{mejlAdressText.Text}", $"{användare.förNamn} {användare.efterNamn} | {användare.AccessNivå}");
                            adminMeny.Show();
                            break;
                        }
                    default:
                        {
                            huvudMenyKundForm kundMeny = new huvudMenyKundForm($"{mejlAdressText.Text}", $"{användare.förNamn} {användare.efterNamn} | {användare.AccessNivå}");
                            kundMeny.Show();
                            break;
                        }
                }
            }
            else
            {
                MessageBox.Show("Inloggningen misslyckades. Kontrollera mejladressen och lösenordet.");
            }
        }

        private void loggaInMenyForm_Load(object sender, EventArgs e)
        {

        }
    }
}
