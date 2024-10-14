using HyraFordon.Affärslager;
using HyraFordon.Datalager;
using HyraFordon.Entiteter;

namespace WinFormGUI
{
    public partial class Form1 : Form
    {
        //Instansiera AnvändarereKontroller
        private AnvändareKontroller användareKontroller = new AnvändareKontroller();
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        ///När användaren klickar på Logga så skapas en instans av "LoggaIn formen", där användaren
        ///kommer att mata in värden.
        ///
        /// </summary>

        private void btnLoggaIn_Click(object sender, EventArgs e)
        {
            using (LoggaIn loginForm = new LoggaIn())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Hämta mejladress och lösenord från inloggningsformuläret
                    string mejlAdress = loginForm.mejladress;
                    string lösenord = loginForm.lösenord;

                    // Använd affärslagret för att försöka logga in
                    var session = användareKontroller.LoggaIn(mejlAdress, lösenord);

                    if (session != null)
                    {
                        MessageBox.Show("Inloggning lyckades!");
                        // Här kan du navigera vidare i applikationen, exempelvis till en huvudmeny

                    }
                    else
                    {
                        MessageBox.Show("Inloggning misslyckades. Kontrollera mejladress och lösenord.");
                    }
                }
            }
            
        }

        private void btnSkapaKonto_Click(object sender, EventArgs e)
        {
            using (SkapaKonto skapaKonto = new SkapaKonto())
            {
                if (skapaKonto.ShowDialog() == DialogResult.OK)
                {
                    // Hämta användarens inmatade uppgifter
                    string förnamn = skapaKonto.Förnamn;
                    string efternamn = skapaKonto.Efternamn;
                    string mejlAdress = skapaKonto.MejlAdress;
                    string lösenord = skapaKonto.Lösenord;

                    // Skapa ny person (standard Kund)
                    Databas databas = Databas.Instans;
                    Person nyPerson = databas.SkapaKund(förnamn, efternamn, "Kund");

                    // Skapa ny användare kopplad till personen
                    try
                    {
                        Användare nyAnvändare = databas.SkapaAnvändare(nyPerson, mejlAdress, lösenord);
                        MessageBox.Show("Kontot har skapats!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message); // Hantera fel om mejladressen redan finns
                    }
                    
                }
            }
            
        }

    }
}
