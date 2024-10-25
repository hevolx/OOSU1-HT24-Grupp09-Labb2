using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaFordon : Form
    {
        private MenyKontext menyKontext;
        public SkapaFordon(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
            HämtaStationComboBox();
            HämtaStatusComboBox();
            HämtaTypComboBox();

        }
        public List<Station> HämtaStationer()
        {
            // Logik för att hämta stationer
            // Exempel: return stationKontroller.HämtaStationer();
            return menyKontext.stationKontroller.HämtaStationer();
        }
        private void HämtaTypComboBox()
        {
            // Hämta fordonstyper och lägg till i typComboBox
            typComboBox.DataSource = menyKontext.fordonKontroller.HämtaFordonTyp();
        }

        private void HämtaStatusComboBox()
        {
            // Hämta statusar och lägg till i statusComboBox
            statusComboBox.DataSource = menyKontext.fordonKontroller.HämtaFordonStatus();
        }
        private void HämtaStationComboBox()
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
            Station tillhörStation = stationComboBox.SelectedItem as Station;
            int batterinivå;
            bool ärBatterinivåGiltig = int.TryParse(batteriNivåTextBox.Text, out batterinivå);

            if (!ärBatterinivåGiltig || batterinivå < 0 || batterinivå > 100)
            {
                // Om det inte är giltigt, visa ett meddelande
                MessageBox.Show("Skriv in en batterinivå som är mellan 0 och 100.", "Försök igen");
                return;
            }

            // Skapa nytt fordon
            Fordon nyttFordon = new Fordon(0, typ, batterinivå, status, tillhörStation);

            // Lägg till fordonet via kontroller
            FordonKontroller fordonKontroller = new FordonKontroller();
            fordonKontroller.LäggTillFordon(nyttFordon);

            // Bekräfta skapande av fordon
            MessageBox.Show($"Fordon har skapats: {nyttFordon.ToString()}");
        }
    }
}
