using HyraFordon.Affärslager;
using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class StationMeny : Form
    {

        private StationKontroller stationKontroller { get; set; }
        private Användare inloggadAnvändare { get; set; }
        public StationMeny(Användare inloggadAnvändare)
        {
            InitializeComponent();
            inloggadMeddelandeLabel.Text = $"{inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn} | {inloggadAnvändare.AccessNivå}";
            stationKontroller = new StationKontroller();
            this.inloggadAnvändare = inloggadAnvändare;
            VisaStationLista();
        }

        private void VisaStationLista()
        {
            listBoxStation.Items.Clear(); // Rensa listan först

            // Hämta lista över stationer från stationKontroller
            List<Station> stationLista = stationKontroller.HämtaStationer();

            // Lägg till varje station i listan
            foreach (var station in stationLista)
            {
                listBoxStation.Items.Add(station); // Lägger till station-objektet. ToString() anropas automatiskt.
            }
        }

        private void btnVisaFordon_Click(object sender, EventArgs e)
        {
            if (listBoxStation.SelectedItem != null)
            {
                var valdStation = (Station)listBoxStation.SelectedItem; // Kasta vald post till Station
                FordonMeny fordonMeny = new FordonMeny(valdStation, inloggadAnvändare); // Skicka vald station till nästa fönster
                fordonMeny.Show();
            }
            else
            {
                MessageBox.Show("Vänligen välj en station.");
            }
        }

        private void StationMeny_Load(object sender, EventArgs e)
        {

        }
    }
}
