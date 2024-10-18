using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class FordonMeny : Form
    {
        private StationKontroller stationKontroller { get; set; }
        private Station selectedStation { get; set; }
        private Hyrning aktuellHyrning { get; set; }
        private Användare inloggadAnvändare { get; set; }
        public FordonMeny(Station station, Användare inloggadAnvändare)
        {
            InitializeComponent();
            stationKontroller = new StationKontroller();

            inloggadMeddelandeLabel.Text = $"{inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn} | {inloggadAnvändare.AccessNivå}";

            selectedStation = station;
            VisaFordonsLista();
            this.inloggadAnvändare = inloggadAnvändare;

        }
        private void VisaFordonsLista()
        {
            listBoxFordon.Items.Clear(); // Rensa listan först
            var fordonLista = stationKontroller.HämtaFordonPlaceradStation(selectedStation.StationNamn);
            foreach (var fordon in fordonLista)
            {
                listBoxFordon.Items.Add(fordon); // Lägger till fordon-objektet
            }
        }
        #region "Button hyr fordon"
        private void btnHyr_Click(object sender, EventArgs e)
        {
            if (listBoxFordon.SelectedItem != null)
            {
                var valtFordon = (Fordon)listBoxFordon.SelectedItem; // Nu kan vi kasta till Fordon

                if (valtFordon.Status == "Tillgänglig")
                {
                    aktuellHyrning = new Hyrning(valtFordon);
                    valtFordon.Status = "Upptagen";
                    MessageBox.Show("Hyran har börjat!");


                    // Logik för att uppdatera fordonets status i databasen
                }
                else
                {
                    MessageBox.Show("Fordonet är inte tillgängligt.");
                }
            }
            else
            {
                MessageBox.Show("Vänligen välj ett fordon.");
            }
        }
        #endregion

        #region "Button Avsluta hyrning"
        private void btnAvslutaHyrning_Click(object sender, EventArgs e)
        {
            if (aktuellHyrning != null)
            {
                aktuellHyrning.AvslutaHyra(); // Ändrade parametern inloggadanvändare
                MessageBox.Show($"Hyra avslutad! Kostnad: {aktuellHyrning.Kostnad} kr");

                // Uppdatera status för fordon i databasen och spara hyreshistorik
                inloggadAnvändare.LäggTillHyresHistorik(aktuellHyrning); // Lägg till hyrningen i användarens hyreshistorik

                // Logik för att uppdatera fordonets status i databasen, om det behövs
                // exempel: stationKontroller.UppdateraFordonStatus(aktuellHyrning.Fordon);

                // Nollställ aktuellHyrning om du vill
                aktuellHyrning = null;
            }
            else
            {
                MessageBox.Show("Ingen aktiv hyra.");
            }
        }
        #endregion

        private void FordonMeny_Load(object sender, EventArgs e)
        {

        }
    }
}
