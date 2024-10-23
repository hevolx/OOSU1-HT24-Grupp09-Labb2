using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class StationMeny : Form
    {

        private MenyKontext kontext { get; set; }
        private Användare inloggadAnvändare { get; set; }
        public StationMeny(MenyKontext kontext)
        {
            InitializeComponent();
            this.kontext = kontext;
            this.inloggadAnvändare = kontext.session.användare;
            //inloggadMeddelandeLabel.Text = $"{inloggadAnvändare.förNamn} {inloggadAnvändare.efterNamn} | {inloggadAnvändare.AccessNivå}";
            //stationKontroller = new StationKontroller();
            //fordonKontroller = new FordonKontroller();
            VisaStationLista();
        }

        private void VisaStationLista()
        {
            listBoxStation.Items.Clear(); // Rensa listan först
            kontext.fordonKontroller.UppdateraAntalFordonVidStation();
            // Hämta lista över stationer från stationKontroller
            List<Station> stationLista = kontext.stationKontroller.HämtaStationer();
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
                Station valdStation = listBoxStation.SelectedItem as Station; // Kasta vald post till Station
                FordonMeny fordonMeny = new FordonMeny(valdStation, kontext); // Skicka vald station till nästa fönster
                fordonMeny.Show();
            }
            else
            {
                MessageBox.Show("Vänligen välj en station.");
            }
        }
    }
}
