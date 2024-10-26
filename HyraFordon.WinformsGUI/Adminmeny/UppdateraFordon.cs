using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class UppdateraFordon : Form
    {
        private Fordon fordon;
        private MenyKontext menyKontext;
        public UppdateraFordon(Fordon fordon, MenyKontext menyKontext)
        {
            this.fordon = fordon;
            this.menyKontext = menyKontext;
            InitializeComponent();

            HämtaStationComboBox();
            HämtaStatusComboBox();
            HämtaBatteriTextBox();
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
        private void HämtaBatteriTextBox()
        {
            // Hämta statusar och lägg till i statusComboBox
            batteriNivåTextBox.Text = fordon.Batterinivå.ToString();
        }
        private void HämtaStationComboBox()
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
