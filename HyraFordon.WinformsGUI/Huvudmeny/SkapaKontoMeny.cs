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
            string förNamn = KontrolleraInmatning(förNamnText.Text, "Förnamn");
            string efterNamn = KontrolleraInmatning(efterNamnText.Text, "Efternamn");
            string mejlAdress = KontrolleraInmatning(mejlAdressText.Text, "Mejladress");
            string lösenOrd = KontrolleraInmatning(lösenOrdText.Text, "Lösenord");

            // Kontrollera om något av fälten är null (ogiltig inmatning)
            if (förNamn == null || efterNamn == null || mejlAdress == null || lösenOrd == null)
            {
                return; // Avbryt registreringen om inmatningen inte är giltig
            }

            if (lösenOrd == "admin")
            {
                accessNivå = "Administratör";
            }
            else
            {
                accessNivå = "Kund";
            }
            // Kontrollera om mejladressen redan finns
            Användare existerandeAnvändare = användareKontroller.HämtaAnvändaren(mejlAdress);
            if (existerandeAnvändare != null)
            {
                // Om mejladressen redan finns, visa felmeddelande och returnera
                MessageBox.Show($"Mejladress: {mejlAdress} finns redan. Vänligen ange en annan mejladress.");
                return;
            }

            // Skapa ny användare om mejladressen inte finns
            Användare nyAnvändare = new Användare(mejlAdress, lösenOrd, accessNivå);
            Person nyPerson = new Person(nyAnvändare, förNamn, efterNamn);
            nyAnvändare.Person = nyPerson;
            switch (accessNivå)
            {
                case "Kund":
                    {
                        personKontroller.SkapaKund(mejlAdress, lösenOrd, förNamn, efterNamn, nyAnvändare.AccessNivå);
                        MessageBox.Show($"Du kan nu logga in med: {mejlAdress}", "Skapat konto");
                        break;
                    }
                case "Administratör":
                    {
                        personKontroller.SkapaAdministratör(mejlAdress, lösenOrd, förNamn, efterNamn, nyAnvändare.AccessNivå);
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
