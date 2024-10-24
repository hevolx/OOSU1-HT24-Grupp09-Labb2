using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaFordon : Form
    {
        private Fordon fordon;
        private MenyKontext kontext;
        public SkapaFordon(MenyKontext kontext)
        {
            this.kontext = kontext;
            InitializeComponent();
            FyllIStationComboBox();
            FyllIStatusComboBox();
            FyllITypComboBox();

        }
        public List<Station> HämtaStationer()
        {
            // Logik för att hämta stationer
            // Exempel: return stationKontroller.HämtaStationer();
            return kontext.stationKontroller.HämtaStationer();
        }
        private void FyllITypComboBox()
        {
            // Hämta fordonstyper och lägg till i typComboBox
            typComboBox.DataSource = kontext.fordonKontroller.HämtaFordonTyp();
        }

        private void FyllIStatusComboBox()
        {
            // Hämta statusar och lägg till i statusComboBox
            statusComboBox.DataSource = kontext.fordonKontroller.HämtaFordonStatus();
        }
        private void FyllIStationComboBox()
        {
            // Hämta stationer och sätt DataSource för stationComboBox
            stationComboBox.DataSource = HämtaStationer();
            stationComboBox.DisplayMember = "stationNamn"; // Anta att Station har en egenskap som heter stationNamn
            stationComboBox.ValueMember = "stationNamn"; // Om du har en ID-egenskap, ställ in ValueMember
        }
        private void läggTillFordonButton_Click(object sender, EventArgs e)
        {
            string typ = typComboBox.SelectedItem.ToString();
            string status = statusComboBox.SelectedItem.ToString();
            string stationNamn = stationComboBox.SelectedItem.ToString();
            int batterinivå;
            bool ärBatterinivåGiltig = int.TryParse(batteriNivåTextBox.Text, out batterinivå);

            if (!ärBatterinivåGiltig || batterinivå < 0 || batterinivå > 100)
            {
                // Om det inte är giltigt, visa ett meddelande
                MessageBox.Show("Skriv in en batterinivå som är mellan 0 och 100.", "Försök igen");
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
        private string KontrolleraInmatning(object inmatning, string fältNamn)
        {
            while (inmatning == null)
            {
                MessageBox.Show($"Vänligen välj en {fältNamn} för fordonet.", "Försök igen");
                return null;
            }
            return inmatning.ToString();
        }
    }
}
