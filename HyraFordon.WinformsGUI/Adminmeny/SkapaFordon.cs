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
          
            #region "ComboBox alternativ"
            typComboBox.Items.Add("Elspark");
            typComboBox.Items.Add("Elscooter");

            statusComboBox.Items.Add("Tillgänglig");
            statusComboBox.Items.Add("Laddning");
            statusComboBox.Items.Add("Trasig");

            stationComboBox.Items.Add("Soltorget Station");
            stationComboBox.Items.Add("Kungsbacken Station");
            stationComboBox.Items.Add("Vinterparken Station");
            #endregion
        }

        private void läggTillFordonButton_Click(object sender, EventArgs e)
        {
            #region "Kontroll"
            string typ = KontrolleraInmatning(typComboBox.SelectedItem, "typ");
            string status = KontrolleraInmatning(statusComboBox.SelectedItem, "status");
            string stationNamn = KontrolleraInmatning(stationComboBox.SelectedItem, "station");
            int batterinivå;
            bool ärBatterinivåGiltig = int.TryParse(batteriNivåTextBox.Text, out batterinivå);
            if (typ == null || status == null || stationNamn == null) return;

            if (!ärBatterinivåGiltig || batterinivå < 0 || batterinivå > 100)
            {
                // Om det inte är giltigt, visa ett meddelande
                MessageBox.Show("Skriv in en batterinivå som är mellan 0 och 100.", "Försök igen");
                return;
            }
            #endregion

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
