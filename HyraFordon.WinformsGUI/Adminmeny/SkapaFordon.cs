using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaFordon : Form
    {
        // Egenskap
        private MenyKontext menyKontext;
        
        // Konstruktor
        public SkapaFordon(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
            HämtaTypComboBox();
            HämtaStatusComboBox();
            HämtaStationComboBox();
        }

        /// <summary>
        /// Hämtar en lista över stationer via databasen.
        /// Denna metod fungerar som ett gränssnitt mellan den aktuella klassen och stationkontrollern.
        /// </summary>
        public List<Station> HämtaStationer()
        {
            return menyKontext.stationKontroller.HämtaStationer();
        }

        /// <summary>
        /// Hämta fordonstyper från fordonKontroller och lägger det i typComboBox
        /// </summary>
        private void HämtaTypComboBox()
        {
            typComboBox.DataSource = menyKontext.fordonKontroller.HämtaFordonTyp();
        }

        /// <summary>
        /// Hämta fordonsstatusar från fordonKontroller och lägger det i statusComboBox
        /// </summary>
        private void HämtaStatusComboBox()
        {
            statusComboBox.DataSource = menyKontext.fordonKontroller.HämtaFordonStatus();
        }

        /// <summary>
        /// Hämtar en lista över stationer och ställer in den som datakälla för stationComboBox.
        /// Denna metod sätter också vilket fält som ska visas och vilket som ska användas som värde.
        /// </summary>
        private void HämtaStationComboBox()
        {
            stationComboBox.DataSource = HämtaStationer();
            stationComboBox.DisplayMember = "stationNamn";
            stationComboBox.ValueMember = "stationNamn";
        }

        /// <summary>
        /// Klickhändelsen för att lägga till ett nytt fordon.
        /// Samlar in information från användarens inmatning och validerar batterinivån innan ett nytt fordon läggs till.
        /// </summary>
        private void läggTillFordonButton_Click(object sender, EventArgs e)
        {
            string typ = typComboBox.SelectedItem.ToString();
            string status = statusComboBox.SelectedItem.ToString();
            Station tillhörStation = stationComboBox.SelectedItem as Station;
            int batterinivå;
            bool ärBatterinivåGiltig = int.TryParse(batteriNivåTextBox.Text, out batterinivå);

            if (!ärBatterinivåGiltig || batterinivå < 0 || batterinivå > 100)
            {
                MessageBox.Show("Skriv in en batterinivå som är mellan 0 och 100.", "Försök igen");
                return;
            }

            Fordon nyttFordon = new Fordon(0, typ, batterinivå, status, tillhörStation);

            FordonKontroller fordonKontroller = new FordonKontroller();
            fordonKontroller.LäggTillFordon(nyttFordon);

            MessageBox.Show($"Fordon har skapats: {nyttFordon.ToString()}");
        }
    }
}
