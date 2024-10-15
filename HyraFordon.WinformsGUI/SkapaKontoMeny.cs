using HyraFordon.Affärslager;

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

            switch (accessNivå)
            {
                case "Kund":
                    {
                        personKontroller.SkapaKund(mejlAdressText.Text, lösenOrdText.Text, förNamnText.Text,
                            efterNamnText.Text, accessNivå);
                        huvudMenyKundForm skapaKund = new($"{mejlAdressText.Text}", $"{lösenOrdText.Text}, {förNamnText.Text} {efterNamnText.Text} {accessNivå}");
                        skapaKund.Show();
                        break;
                    }
                case "Administratör":
                    {
                        personKontroller.SkapaAdministratör(mejlAdressText.Text, lösenOrdText.Text, förNamnText.Text,
                            efterNamnText.Text, accessNivå);
                        huvudMenyAdminForm skapaAdmin = new($"{mejlAdressText.Text} {lösenOrdText.Text} {förNamnText.Text} " +
                            $"{efterNamnText.Text} | {accessNivå}");
                        skapaAdmin.Show();
                        break;
                    }
            }
            //Användare användare = användareKontroller.SkapaAnvändaren(person, mejlAdressText.Text, lösenOrdText.Text);
            //Session användarSession = new Session(användare);
        }
    }
}
