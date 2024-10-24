using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class StationMeny : Form
    {
        private MenyKontext menyKontext { get; set; }
        public StationMeny(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
            VisaStationLista();
        }

        private void VisaStationLista()
        {
            listBoxStation.Items.Clear(); // Rensa listan först
            menyKontext.fordonKontroller.UppdateraAntalFordonVidStation();
            // Hämta lista över stationer från stationKontroller
            List<Station> stationLista = menyKontext.stationKontroller.HämtaStationer();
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
                FordonMeny fordonMeny = new FordonMeny(valdStation, menyKontext); // Skicka vald station till nästa fönster
                fordonMeny.Show();
            }
            else
            {
                MessageBox.Show("Vänligen välj en station.");
            }
        }
    }
}
