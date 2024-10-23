using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class FordonMeny : Form
    {
        private MenyKontext kontext;
        private Station station { get; set; }
        private Hyrning aktuellHyrning { get; set; }
        private Användare inloggadAnvändare { get; set; }
        public FordonMeny(Station station, MenyKontext kontext)
        {
            InitializeComponent();
            this.station = station;
            this.kontext = kontext;
            this.inloggadAnvändare = kontext.session.användare;
            VisaFordonsLista();
        }
        private void VisaFordonsLista()
        {
            listBoxFordon.Items.Clear(); // Rensa listan först
            List<Fordon> fordonLista = kontext.stationKontroller.HämtaFordonPlaceradStation(station.StationNamn);
            foreach (Fordon fordon in fordonLista)
            {
                listBoxFordon.Items.Add(fordon); // Lägger till fordon-objektet
            }
        }
        #region "Button hyr fordon"
        private void btnHyr_Click(object sender, EventArgs e)
        {
            if (listBoxFordon.SelectedItem != null)
            {
                Fordon valtFordon = listBoxFordon.SelectedItem as Fordon; // Nu kan vi kasta till Fordon

                if (valtFordon.Status == "Tillgänglig")
                {
                    aktuellHyrning = new Hyrning(valtFordon);
                    valtFordon.Status = "Upptagen";
                    MessageBox.Show("Hyran har börjat!");


                    // Logik för att uppdatera fordonets status i databasen
                }
                else
                {
                    MessageBox.Show("Fordonet är inte tillgängligt.", "Fel");
                }
            }
            else
            {
                MessageBox.Show("Vänligen välj ett fordon.", "Försök igen");
            }
        }
        #endregion

        #region "Button Avsluta hyrning"
        private void btnAvslutaHyrning_Click(object sender, EventArgs e)
        {
            if (aktuellHyrning == null)
            {
                MessageBox.Show("Ingen aktiv hyra att avsluta.", "Fel");
                return;
            }
            // Om aktuell hyrning finns, avsluta hyran
            aktuellHyrning.AvslutaHyra();
            MessageBox.Show($"Hyra avslutad! Kostnad: {aktuellHyrning.Kostnad} kr");

            // Uppdatera fordonets status och lägg till i användarens hyreshistorik
            inloggadAnvändare.LäggTillHyresHistorik(aktuellHyrning);

            // Nollställ hyrningen efter att den avslutats
            aktuellHyrning = null;
        }
        #endregion
    }
}
