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
            string stationInfo;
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
                string stationInfo = $"{station.StationNamn}\t| Antal fordon: {station.AntalFordon}\t| Tillgängliga: {station.AntalTillgängligaFordon}";
                stationerListBox.Items.Add(stationInfo);
            }
        }

        private void tillVisaFordonButton_Click(object sender, EventArgs e)
        {

            visaFordonForm visaFordon = new visaFordonForm();
            visaFordon.Show();
        }
    }
}
