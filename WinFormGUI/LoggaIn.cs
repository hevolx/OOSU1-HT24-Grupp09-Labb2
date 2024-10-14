using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WinFormGUI
{
    public partial class LoggaIn : Form
    {
        //Representerar användarens inmatade värden
        public string mejladress { get; private set; }
        public string lösenord { get; private set; }
        public LoggaIn()
        {
            InitializeComponent();
        }

        private void btnLoggaIn_Click(object sender, EventArgs e)
        {
            // Tar emot användarens input och lagras i attributen
            mejladress = txtMejl.Text;
            lösenord = txtLösenord.Text;

            // Stäng form och returnera OK
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
