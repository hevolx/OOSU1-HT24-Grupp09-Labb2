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
                string accessNivå;
                if (lösenOrdText.Text == "admin")
                {
                    accessNivå = "Administratör";
                }
                else { accessNivå = "Kund"; }
                // Gör hämta metod för att hämta objektet.
                switch (lösenOrdText.Text)
                {
                    case "admin":
                        {
                            huvudMenyKundForm adminMeny = new($"{mejlAdressText.Text}", $"{användare.förNamn} {användare.efterNamn}");
                            adminMeny.Show();
                            break;
                        }
                    default:
                        {
                            break;
                            //    huvudMenyAdminForm kundMeny = new huvudMenyAdminForm($"{användare.Person.Förnamn} {användare.Person.Efternamn} | {accessNivå}");
                            //    kundMeny.Show();
                            //    break;
                        }
                }
            }
            else
            {
                MessageBox.Show("Inloggningen misslyckades. Kontrollera mejladressen och lösenordet.");
            }
        }
    }
}
