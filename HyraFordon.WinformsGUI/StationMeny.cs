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
    public partial class StationMeny : Form
    {
        private Användare inloggadAnvändare; //Lagt till
        private AnvändareKontroller användareKontroller { get; set; }
        private PersonKontroller personKontroller { get; set; }
        private StationKontroller stationKontroller;
        public StationMeny(Användare inloggadAnvändare)
        {
            InitializeComponent();
            this.inloggadAnvändare = inloggadAnvändare; //Lagt till
            stationKontroller = new StationKontroller();
            

        }



        #region "Inte viktigt"
        private void btnStation1_Click(object sender, EventArgs e)
        {

        }

        private void btnStation2_Click(object sender, EventArgs e)
        {

        }

        private void btnStation3_Click(object sender, EventArgs e)
        {

        }

        private void txtValdStation_Click(object sender, EventArgs e)
        {


        }
        #endregion
        private void btnVisaFordon_Click(object sender, EventArgs e)
        {
            string valdStation = txtValdStation.Text.ToLower();
            var station = stationKontroller.HämtaStation(valdStation);
            if (station != null)
            {
                FordonMeny FordonMeny = new FordonMeny(station, inloggadAnvändare); //Lagt till
                FordonMeny.Show();


            }
            else
            {
                MessageBox.Show("Stationen hittades inte.");
            }
        }

        private void StationMeny_Load(object sender, EventArgs e)
        {

        }
    }
}
