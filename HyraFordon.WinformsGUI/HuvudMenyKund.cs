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
    public partial class huvudMenyKundForm : Form
    {
        private string inloggadKund;
        public huvudMenyKundForm(string message)
        {
            InitializeComponent();
            inloggadKund = message;
            inloggadKundLabel.Text = inloggadKund;
        }

        private void åkhistorikButton_Click(object sender, EventArgs e)
        {

        }

        private void visaPersonuppgifterButton_Click(object sender, EventArgs e)
        {

        }

        private void hyraFordonButton_Click(object sender, EventArgs e)
        {

        }
    }
}
