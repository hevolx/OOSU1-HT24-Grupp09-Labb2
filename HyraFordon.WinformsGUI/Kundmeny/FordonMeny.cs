using HyraFordon.Entiteter;

namespace HyraFordon.WinformsGUI
{
    public partial class FordonMeny : Form
    {
        // Egenskaper
        private MenyKontext menyKontext;
        private Station station;
        private Hyrning aktuellHyrning;

        // Konstruktor
        public FordonMeny(Station station, MenyKontext menyKontext)
        {
            this.station = station;
            this.menyKontext = menyKontext;
            InitializeComponent();
            VisaFordonsLista();
        }

        /// <summary>
        /// Visar listan över fordon som är placerade på en specifik station 
        /// i listBoxFordon-kontrollen.
        /// </summary>
        private void VisaFordonsLista()
        {
            listBoxFordon.Items.Clear();  
            List<Fordon> fordonLista = menyKontext.stationKontroller.HämtaFordonPlaceradStation(station.StationNamn);
            foreach (Fordon fordon in fordonLista)
            {
                listBoxFordon.Items.Add(fordon); 
            }
        }
        #region "Button hyr fordon"
        /// <summary>
        /// Hanterar klickhändelsen för knappen hyrButton. 
        /// Startar en hyra för det valda fordonet om det är tillgängligt.
        /// </summary>
        private void hyrButton_Click(object sender, EventArgs e)
        {
            if (listBoxFordon.SelectedItem != null)
            {
                Fordon valtFordon = listBoxFordon.SelectedItem as Fordon; // Nu kan vi kasta till Fordon

                if (valtFordon.Status == "Tillgänglig")
                {
                    aktuellHyrning = new Hyrning(valtFordon);
                    valtFordon.Status = "Upptagen";
                    MessageBox.Show("Hyran har börjat!");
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
        /// <summary>
        /// Hanterar klickhändelsen för knappen avslutaHyrningButton. 
        /// Avslutar den pågående hyran om en aktiv hyra finns.
        /// </summary>
        private void avslutaHyrningButton_Click(object sender, EventArgs e)
        {
            if (aktuellHyrning == null)
            {
                MessageBox.Show("Ingen aktiv hyra att avsluta.", "Fel");
                return;
            }
            
            aktuellHyrning.AvslutaHyra();
            MessageBox.Show($"Hyra avslutad! Kostnad: {aktuellHyrning.Kostnad} kr");

            menyKontext.session.Användare.LäggTillHyresHistorik(aktuellHyrning);

            MessageBox.Show($"Hyra avslutad! Kostnad: {aktuellHyrning.Kostnad} kr");           
            menyKontext.session.Användare.LäggTillHyresHistorik(aktuellHyrning);           
            aktuellHyrning = null;
        }
        #endregion
    }
}
