using HyraFordon.Affärslager;
using HyraFordon.Datalager;
using HyraFordon.Entiteter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace HyraFordon.WinformsGUI
{
    public partial class FordonMeny : Form
    {
        private StationKontroller stationKontroller { get; set; }
        private Station selectedStation { get; set; }
        private Hyrning aktuellHyrning { get; set; }
        private Användare inloggadAnvändare { get; set; }
        private string inloggadMeddelande { get; set; }
        public FordonMeny(Station station, Användare inloggadAnvändare, string meddelande)
        {
            InitializeComponent();
            stationKontroller = new StationKontroller();

            inloggadMeddelande = meddelande;
            inloggadMeddelandeLabel.Text = inloggadMeddelande;

            selectedStation = station;
            VisaFordonsLista();
            this.inloggadAnvändare = inloggadAnvändare;

        }
        private void VisaFordonsLista()
        {
            listBoxFordon.Items.Clear(); // Rensa listan först
            var fordonLista = stationKontroller.HämtaFordonsFörStation(selectedStation.StationNamn);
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

                if (valtFordon.status == "Tillgänglig")
                {
                    aktuellHyrning = new Hyrning(valtFordon);
                    valtFordon.status = "Upptagen";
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
                aktuellHyrning.AvslutaHyra();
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
