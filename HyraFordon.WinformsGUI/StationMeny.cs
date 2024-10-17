using HyraFordon.Affärslager;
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
    public partial class StationMeny : Form
    {
        
        private StationKontroller stationKontroller { get; set; }
        private Användare inloggadAnvändare { get; set; }
        private string inloggadMeddelande { get; set; }
        public StationMeny(Användare inloggadAnvändare, string meddelande)
        {
            InitializeComponent();
            inloggadMeddelande = meddelande;
            inloggadMeddelandeLabel.Text = inloggadMeddelande;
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
            if(listBoxStation.SelectedItem != null)
            {
                var valdStation = (Station)listBoxStation.SelectedItem; // Kasta vald post till Station
                FordonMeny fordonMeny = new FordonMeny(valdStation, inloggadAnvändare, inloggadMeddelande); // Skicka vald station till nästa fönster
                fordonMeny.Show();
            }
            else
            {
                MessageBox.Show("Vänligen välj en station.");
            }
        }
    }
}
