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
using System.Windows.Forms.VisualStyles;

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaFordon : Form
    {
        private StationKontroller stationsKontroller;
        public SkapaFordon()
        {
            InitializeComponent();
            stationsKontroller = new StationKontroller();
            typComboBox.Items.Add("Elspark");
            typComboBox.Items.Add("Elcykel");

            statusComboBox.Items.Add("Tillgänglig");
            statusComboBox.Items.Add("Laddning");
            statusComboBox.Items.Add("Trasig");

            stationComboBox.Items.Add("station1");
            stationComboBox.Items.Add("station2");
            stationComboBox.Items.Add("station3");

        }
        public void FyllaComboBox()
        {

        }

        private void läggTillFordonButton_Click(object sender, EventArgs e)
        {
            // Hämta värden från kontroller
            string typ = typComboBox.SelectedItem.ToString();
            int batterinivå;
            if (!int.TryParse(batteriNivåTextBox.Text, out batterinivå) || batterinivå < 0 || batterinivå > 100)
            {
                MessageBox.Show("Vänligen ange en giltig batterinivå mellan 0 och 100.");
                return;
            }

            string status = statusComboBox.SelectedItem.ToString();
            string stationNamn = stationComboBox.SelectedItem.ToString();

            // Hämta station objektet
            Station tillhörStation = stationsKontroller.HämtaStation(stationNamn);

            // Skapa nytt fordon
            Fordon nyttFordon = new Fordon(0, typ, batterinivå, status, tillhörStation);

            // Lägg till fordonet via kontroller
            FordonKontroller fordonKontroller = new FordonKontroller();
            fordonKontroller.LäggTillFordon(nyttFordon);

            // Bekräfta skapande av fordon
            MessageBox.Show($"Fordon har skapats: {nyttFordon.ToString()}");

            // Stäng formen eller nollställ kontroller
            this.Close(); // eller nollställ kontrollerna för att skapa ett nytt fordon
        }

        private void SkapaFordon_Load(object sender, EventArgs e)
        {

        }
    }
}
