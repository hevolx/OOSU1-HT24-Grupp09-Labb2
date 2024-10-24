using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class UppdateraFordon : Form
    {
        private Fordon fordon;
        private MenyKontext kontext;
        public UppdateraFordon(Fordon fordon, MenyKontext kontext)
        {
            this.fordon = fordon;
            this.kontext = kontext;
            InitializeComponent();

            FyllIStationComboBox();
            FyllIStatusComboBox();
            FyllIBatteriComboBox();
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
        private void FyllIBatteriComboBox()
        {
            // Hämta statusar och lägg till i statusComboBox
            batteriNivåTextBox.Text = fordon.Batterinivå.ToString();
        }
        private void FyllIStationComboBox()
        {
            // Hämta stationer och sätt DataSource för stationComboBox
            stationComboBox.DataSource = HämtaStationer();
            stationComboBox.DisplayMember = "stationNamn"; // Anta att Station har en egenskap som heter stationNamn
            stationComboBox.ValueMember = "stationNamn"; // Om du har en ID-egenskap, ställ in ValueMember
        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {
            // Uppdatera fordonets egenskaper
            fordon.Typ = typComboBox.Text;
            fordon.Batterinivå = int.Parse(batteriNivåTextBox.Text);
            fordon.Status = statusComboBox.SelectedItem.ToString();
            fordon.TillhörStation = stationComboBox.SelectedItem as Station; // Välj den station som användaren valt

            // Bekräfta uppdateringen av fordon
            MessageBox.Show($"Fordon har uppdaterats: {fordon.ToString()}");
        }
    }
}
