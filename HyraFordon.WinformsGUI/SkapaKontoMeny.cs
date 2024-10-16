using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class skapaKontoMenyForm : Form
    {
        public PersonKontroller personKontroller { get; set; }
        public AnvändareKontroller användareKontroller { get; set; }
        public skapaKontoMenyForm()
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();
        }

        private void registreraButton_Click(object sender, EventArgs e)
        {
            string accessNivå;

            if (lösenOrdText.Text == "admin")
            {
                accessNivå = "Administratör";
            }
            else
            {
                accessNivå = "Kund";
            }
            // Kontrollera om mejladressen redan finns
            Användare existerandeAnvändare = användareKontroller.HämtaAnvändaren(mejlAdressText.Text);
            if (existerandeAnvändare != null)
            {
                // Om mejladressen redan finns, visa felmeddelande och returnera
                MessageBox.Show($"Mejladress: {mejlAdressText.Text} finns redan. Vänligen ange en annan mejladress.");
                return;
            }

            // Skapa ny användare om mejladressen inte finns
            Användare nyAnvändare = new Användare(mejlAdressText.Text, lösenOrdText.Text, accessNivå);

            switch (accessNivå)
            {
                case "Kund":
                {
                    personKontroller.SkapaKund(mejlAdressText.Text, lösenOrdText.Text, förNamnText.Text,
                        efterNamnText.Text, nyAnvändare.AccessNivå);
                    huvudMenyKundForm skapaKund = new($"{mejlAdressText.Text}", $"{förNamnText.Text} {efterNamnText.Text} | {nyAnvändare.AccessNivå}");
                    skapaKund.Show();
                    break;
                }
                case "Administratör":
                {
                    personKontroller.SkapaAdministratör(mejlAdressText.Text, lösenOrdText.Text, förNamnText.Text,
                        efterNamnText.Text, nyAnvändare.AccessNivå);
                    huvudMenyAdminForm skapaAdmin = new($"{mejlAdressText.Text}", $"{lösenOrdText.Text} {förNamnText.Text}, {efterNamnText.Text} | {nyAnvändare.AccessNivå}");
                    skapaAdmin.Show();
                    break;
                }
            }
            //Användare användare = användareKontroller.SkapaAnvändaren(person, mejlAdressText.Text, lösenOrdText.Text);
            //Session användarSession = new Session(användare);
        }
    }
}
