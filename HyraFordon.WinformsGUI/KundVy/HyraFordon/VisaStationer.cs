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

namespace HyraFordon.WinformsGUI.KundVy.HyraFordon
{
    public partial class visaStationerForm : Form
    {
        public StationKontroller stationKontroller { get; set; }

        public visaStationerForm()
        {
            InitializeComponent();
            stationKontroller = new StationKontroller();
            LaddaStationer();
        }
        private void LaddaStationer()
        {
            // Hämta stationer från databasen
            List<Station> stationer = stationKontroller.HämtaStationer(); // Se till att ha en metod för att hämta stationer

            // Rensa befintliga objekt i ListBox
            stationerListBox.Items.Clear();

            // Lägg till varje station till ListBox
            foreach (Station station in stationer)
            {
                stationerListBox.Items.Add(station.Namn); // Anta att Station har en egenskap Namn
            }
        }
    }
}
