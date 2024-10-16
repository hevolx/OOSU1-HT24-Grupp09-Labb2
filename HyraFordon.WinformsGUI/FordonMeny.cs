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
        private StationKontroller stationKontroller;
        private Station selectedStation;
        private Hyrning aktuellHyrning;

        public FordonMeny(Station station)
        {
            InitializeComponent();
            stationKontroller = new StationKontroller();
            selectedStation = station;
            VisaFordonsLista();

        }
        private void VisaFordonsLista()
        {
            listBoxFordon.Items.Clear(); // Rensa listan först
            var fordonLista = stationKontroller.HämtaFordonsFörStation(selectedStation.stationNamn);
            foreach (var fordon in fordonLista)
            {
                listBoxFordon.Items.Add(fordon); // Lägger till fordon-objektet
            }
        }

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

        private void btnAvslutaHyrning_Click(object sender, EventArgs e)
        {
            if (aktuellHyrning != null)
            {
                aktuellHyrning.AvslutaHyra();
                MessageBox.Show($"Hyra avslutad! Kostnad: {aktuellHyrning.Kostnad} kr");

                // Uppdatera status för fordon i databasen och spara hyreshistorik
            }
            else
            {
                MessageBox.Show("Ingen aktiv hyra.");
            }
        }
    }
}
