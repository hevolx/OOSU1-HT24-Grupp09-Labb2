using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class UppdateraFordon : Form
    {
        // Egenskaper
        private Fordon fordon;
        private MenyKontext menyKontext;
        
        // Konstruktor
        public UppdateraFordon(Fordon fordon, MenyKontext menyKontext)
        {
            this.fordon = fordon;
            this.menyKontext = menyKontext;
            InitializeComponent();

            HämtaTypComboBox();
            HämtaBatteriTextBox();
            HämtaStatusComboBox();
            HämtaStationComboBox();
        }

        /// <summary>
        /// Hämtar en lista över stationer genom att anropa stationkontrollern.
        /// Denna metod fungerar som ett gränssnitt mellan den aktuella klassen och stationkontrollern.
        /// </summary>
        /// <returns>En lista med stationer.</returns>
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
        /// Hämtar batterinivån från det aktuella fordonet och uppdaterar batteriNivåTextBox med värdet.
        /// </summary>
        private void HämtaBatteriTextBox()
        {
            batteriNivåTextBox.Text = fordon.Batterinivå.ToString();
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
        /// Klickhändelsen för att uppdatera egenskaperna hos det valda fordonet.
        /// Den hämtar data från formulärelement och uppdaterar fordonets typ, batterinivå, status och tillhörande station.
        /// </summary>
        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {
            fordon.Typ = typComboBox.Text;
            fordon.Batterinivå = int.Parse(batteriNivåTextBox.Text);
            fordon.Status = statusComboBox.SelectedItem.ToString();
            fordon.TillhörStation = stationComboBox.SelectedItem as Station; 

            MessageBox.Show($"Fordon har uppdaterats: {fordon.ToString()}");
        }
    }
}
