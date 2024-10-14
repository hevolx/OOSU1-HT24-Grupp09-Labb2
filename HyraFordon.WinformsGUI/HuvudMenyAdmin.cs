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
    public partial class huvudMenyAdminForm : Form
    {
        private string inloggadAdmin;
        public huvudMenyAdminForm(string message)
        {
            InitializeComponent();
            inloggadAdmin = message;
            inloggadAdminLabel.Text = inloggadAdmin;
        }

        private void huvudMenyLabel_Click(object sender, EventArgs e)
        {

        }

        private void taBortFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void uppdateraFordonButton_Click(object sender, EventArgs e)
        {

        }

        private void läggaTillFordonButton_Click(object sender, EventArgs e)
        {

        }
    }
}
