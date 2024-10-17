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

namespace HyraFordon.WinformsGUI
{
    public partial class SkapaFordon : Form
    {
        private StationKontroller stationsKontroller;
        public SkapaFordon()
        {
            InitializeComponent();
            stationsKontroller = new StationKontroller();
            comboBoxTyp.Items.Add("Elspark");
            comboBoxTyp.Items.Add("Elcykel");

            comboBoxStatus.Items.Add("Tillgänglig");
            comboBoxStatus.Items.Add("Laddning");
            comboBoxStatus.Items.Add("Trasig");

            comboBoxStation.Items.Add("station1");
            comboBoxStation.Items.Add("station2");
            comboBoxStation.Items.Add("station3");

        }
        public void FyllaComboBox()
        {

        }

        private void btnSkapaFordon_Click(object sender, EventArgs e)
        {
            // Hämta värden från kontroller
            string typ = comboBoxTyp.SelectedItem.ToString();
            int batterinivå;
            if (!int.TryParse(textBoxBatteriNivå.Text, out batterinivå) || batterinivå < 0 || batterinivå > 100)
            {
                MessageBox.Show("Vänligen ange en giltig batterinivå mellan 0 och 100.");
                return;
            }

            string status = comboBoxStatus.SelectedItem.ToString();
            string stationNamn = comboBoxStation.SelectedItem.ToString();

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
    }

}
