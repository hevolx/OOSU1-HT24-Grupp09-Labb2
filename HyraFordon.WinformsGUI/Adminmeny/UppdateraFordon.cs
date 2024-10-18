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
            typComboBox.Items.Add("Elcykel");

            statusComboBox.Items.Add("Tillgänglig");
            statusComboBox.Items.Add("Laddning");
            statusComboBox.Items.Add("Trasig");

            stationComboBox.Items.Add("station1");
            stationComboBox.Items.Add("station2");
            stationComboBox.Items.Add("station3");
            FyllIFormulär();
        }
        private void FyllIFormulär()
        {
            typComboBox.Text = fordon.Typ; // TextBox för typ
            textBoxBatterinivå.Text = fordon.Batterinivå.ToString(); // TextBox för batterinivå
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

        private void btnSparaÄndringar_Click(object sender, EventArgs e)
        {
            // Uppdatera fordonets egenskaper
            fordon.Typ = typComboBox.Text;
            fordon.Batterinivå = int.Parse(textBoxBatterinivå.Text);
            fordon.Status = statusComboBox.SelectedItem.ToString();
            fordon.TillhörStation = (Station)stationComboBox.SelectedItem; // Välj den station som användaren valt

            // Stäng formuläret
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
