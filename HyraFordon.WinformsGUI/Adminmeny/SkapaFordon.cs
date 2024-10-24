using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaFordon : Form
    {
        private MenyKontext kontext;
        public SkapaFordon(MenyKontext kontext)
        {
            this.kontext = kontext;
            InitializeComponent();
            typComboBox.Items.Add("Elspark");
            typComboBox.Items.Add("Elscooter");

            statusComboBox.Items.Add("Tillgänglig");
            statusComboBox.Items.Add("Laddning");
            statusComboBox.Items.Add("Trasig");

            stationComboBox.Items.Add("Soltorget Station");
            stationComboBox.Items.Add("Kungsbacken Station");
            stationComboBox.Items.Add("Vinterparken Station");

        }

        private void läggTillFordonButton_Click(object sender, EventArgs e)
        {
            string typ = KontrolleraInmatning(typComboBox.SelectedItem.ToString(), "typ");
            string status = KontrolleraInmatning(statusComboBox.SelectedItem.ToString(), "status");
            string stationNamn = KontrolleraInmatning(stationComboBox.SelectedItem.ToString(), "status");
            string batteriNivå = KontrollBatteriNivå(batteriNivåTextBox.Text.ToString());
            int batterinivå;
            if (!int.TryParse(batteriNivåTextBox.Text, out batterinivå) || batterinivå < 0 || batterinivå > 100)
            {
                MessageBox.Show("Vänligen ange en giltig batterinivå mellan 0 och 100.");
                return;
            }


            // Hämta station objektet
            Station tillhörStation = kontext.stationKontroller.HämtaStation(stationNamn);

            // Skapa nytt fordon
            Fordon nyttFordon = new Fordon(0, typ, batterinivå, status, tillhörStation);

            // Lägg till fordonet via kontroller
            FordonKontroller fordonKontroller = new FordonKontroller();
            fordonKontroller.LäggTillFordon(nyttFordon);

            // Bekräfta skapande av fordon
            MessageBox.Show($"Fordon har skapats: {nyttFordon.ToString()}");
        }
        private string KontrolleraInmatning(string inmatning, string fältNamn)
        {
            while (inmatning == null)
            {
                MessageBox.Show($"Vänligen välj en {fältNamn} för fordonet.", "Försök igen");
                return null;
            }
            return inmatning;
        }
        private string KontrollBatteriNivå(string inmatning)
        {
            if (inmatning < 0 || inmatning > 100)
            {
                MessageBox.Show("Vänligen ange en giltig batterinivå mellan 0 och 100.", "Ogiltig batterinivå");
                return -1; // Returnera -1 för att indikera ogiltigt värde
            }
            return inmatning; // Returnera den giltiga batterinivån
        }
    }
}
