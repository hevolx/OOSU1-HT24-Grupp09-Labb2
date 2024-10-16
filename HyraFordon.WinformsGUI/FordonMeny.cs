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
        
        public FordonMeny(Station station)
        {
            InitializeComponent();
            stationKontroller = new StationKontroller();
            selectedStation = station;
            VisaFordonsLista();
            
        }
        private void VisaFordonsLista()
        {
            var fordonLista = stationKontroller.HämtaFordonsFörStation(selectedStation.stationNamn);

            foreach (var fordon in fordonLista)
            {
                string info = $"Typ: {fordon.typ} | Status: {fordon.status} | Batteri: {fordon.batteriNivå}";
                    listBoxFordon.Items.Add(info); // ToString() kommer att visa relevant info
                
            }
        }

        private void btnHyr_Click(object sender, EventArgs e)
        {

        }
    }
}
