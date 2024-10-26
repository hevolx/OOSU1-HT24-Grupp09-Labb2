using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class StationMeny : Form
    {
        // Egenskap
        private MenyKontext menyKontext;
        
        // Konstruktor
        public StationMeny(MenyKontext menyKontext)
        {
            this.menyKontext = menyKontext;
            InitializeComponent();
            VisaStationLista();
        }

        /// <summary>
        /// Visar listan över stationer i listBoxStation-kontrollen.
        /// </summary>
        private void VisaStationLista()
        {
            listBoxStation.Items.Clear(); 
            menyKontext.fordonKontroller.UppdateraAntalFordonVidStation();           
            List<Station> stationLista = menyKontext.stationKontroller.HämtaStationer();          
            foreach (var station in stationLista)
            {
                listBoxStation.Items.Add(station); 
            }
        }

        /// <summary>
        /// Hanterar klickhändelsen för knappen btnVisaFordon. 
        /// Visar en meny med fordon för den valda stationen.
        /// </summary>
        private void btnVisaFordon_Click(object sender, EventArgs e)
        {
            if (listBoxStation.SelectedItem != null)
            {
                Station valdStation = listBoxStation.SelectedItem as Station; 
                FordonMeny fordonMeny = new FordonMeny(valdStation, menyKontext); 
                fordonMeny.Show();
            }
            else
            {
                MessageBox.Show("Vänligen välj en station.");
            }
        }
    }
}
