using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class skapaKontoMenyForm : Form
    {
        private PersonKontroller personKontroller { get; set; }
        private AnvändareKontroller användareKontroller { get; set; }
        private string accessNivå { get; set; }
        public skapaKontoMenyForm()
        {
            InitializeComponent();
            personKontroller = new PersonKontroller();
            användareKontroller = new AnvändareKontroller();
        }

        private void registreraButton_Click(object sender, EventArgs e)
        {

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

            // Skapa ett Person-objekt och koppla det till användaren
            Person nyPerson = new Person(nyAnvändare, förNamnText.Text, efterNamnText.Text);
            nyAnvändare.Person = nyPerson;  // Koppla Person till Användare

            switch (accessNivå)
            {
                case "Kund":
                    {
                        personKontroller.SkapaKund(mejlAdressText.Text, lösenOrdText.Text, förNamnText.Text,
                            efterNamnText.Text, nyAnvändare.AccessNivå);

                        //huvudMenyKundForm skapaKund = new huvudMenyKundForm($"{mejlAdressText.Text}", nyAnvändare);
                        //skapaKund.Show();
                        MessageBox.Show($"Kundkonto nu skapat");
                        break;
                    }
                case "Administratör":
                    {
                        personKontroller.SkapaAdministratör(mejlAdressText.Text, lösenOrdText.Text, förNamnText.Text,
                            efterNamnText.Text, nyAnvändare.AccessNivå);

                        //huvudMenyAdminForm skapaAdmin = new huvudMenyAdminForm($"{mejlAdressText.Text}", nyAnvändare);
                        //skapaAdmin.Show();
                        MessageBox.Show($"Adminkonto nu skapat");
                        break;
                    }
            }
        }
    }
}
