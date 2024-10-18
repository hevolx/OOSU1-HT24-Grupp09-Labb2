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

namespace HyraFordon.WinformsGUI
{
    public partial class UppdateraFordon : Form
    {
        private Fordon fordon;
        private StationKontroller stationsKontroller;
        public UppdateraFordon(Fordon fordon)
        {
            InitializeComponent();
            this.fordon = fordon;
            stationsKontroller = new StationKontroller();
            stationsKontroller = new StationKontroller();
            typComboBox.Items.Add("Elspark");
            typComboBox.Items.Add("Elscooter");

            statusComboBox.Items.Add("Tillgänglig");
            statusComboBox.Items.Add("Laddning");
            statusComboBox.Items.Add("Trasig");

            stationComboBox.Items.Add("Soltorget Station");
            stationComboBox.Items.Add("Kungsbacken Station");
            stationComboBox.Items.Add("Vinterparken Station");
            FyllIFormulär();
        }
        private void FyllIFormulär()
        {
            typComboBox.Text = fordon.Typ; // TextBox för typ
            batteriNivåTextBox.Text = fordon.Batterinivå.ToString(); // TextBox för batterinivå
            statusComboBox.SelectedItem = fordon.Status; // ComboBox för status

            // Anta att du har en lista med stationer
            stationComboBox.DataSource = HämtaStationer(); // Metod för att hämta stationer
            stationComboBox.DisplayMember = "stationNamn"; // Anta att Station har en egenskap som heter stationNamn
            stationComboBox.SelectedItem = fordon.TillhörStation; // Välj den aktuella stationen
        }

        public List<Station> HämtaStationer()
        {
            // Logik för att hämta stationer
            // Exempel: return stationKontroller.HämtaStationer();
            return stationsKontroller.HämtaStationer();
        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {
            // Uppdatera fordonets egenskaper
            fordon.Typ = typComboBox.Text;
            fordon.Batterinivå = int.Parse(batteriNivåTextBox.Text);
            fordon.Status = statusComboBox.SelectedItem.ToString();
            fordon.TillhörStation = (Station)stationComboBox.SelectedItem; // Välj den station som användaren valt
            // Bekräfta skapande av fordon
            MessageBox.Show($"Fordon har uppdaterats: {fordon.ToString()}");
        }
    }
}
