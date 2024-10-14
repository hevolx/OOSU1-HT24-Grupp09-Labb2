namespace WinFormGUI
{
    partial class SkapaKonto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSkapaKonto = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            txtFörnamn = new Label();
            txtEfternamn = new Label();
            txtMejladress = new Label();
            txtSkapaLösenord = new Label();
            SuspendLayout();
            // 
            // btnSkapaKonto
            // 
            btnSkapaKonto.Location = new Point(672, 396);
            btnSkapaKonto.Name = "btnSkapaKonto";
            btnSkapaKonto.Size = new Size(94, 29);
            btnSkapaKonto.TabIndex = 0;
            btnSkapaKonto.Text = "Skapa Konto";
            btnSkapaKonto.UseVisualStyleBackColor = true;
            btnSkapaKonto.Click += btnSkapaKonto_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(52, 86);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(201, 27);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(52, 156);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(201, 27);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(52, 231);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(201, 27);
            textBox3.TabIndex = 3;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(52, 304);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(201, 27);
            textBox4.TabIndex = 4;
            // 
            // txtFörnamn
            // 
            txtFörnamn.AutoSize = true;
            txtFörnamn.Location = new Point(52, 52);
            txtFörnamn.Name = "txtFörnamn";
            txtFörnamn.Size = new Size(67, 20);
            txtFörnamn.TabIndex = 5;
            txtFörnamn.Text = "Förnamn";
            // 
            // txtEfternamn
            // 
            txtEfternamn.AutoSize = true;
            txtEfternamn.Location = new Point(52, 133);
            txtEfternamn.Name = "txtEfternamn";
            txtEfternamn.Size = new Size(77, 20);
            txtEfternamn.TabIndex = 6;
            txtEfternamn.Text = "Efternamn";
            // 
            // txtMejladress
            // 
            txtMejladress.AutoSize = true;
            txtMejladress.Location = new Point(52, 208);
            txtMejladress.Name = "txtMejladress";
            txtMejladress.Size = new Size(80, 20);
            txtMejladress.TabIndex = 7;
            txtMejladress.Text = "Mejladress";
            // 
            // txtSkapaLösenord
            // 
            txtSkapaLösenord.AutoSize = true;
            txtSkapaLösenord.Location = new Point(52, 281);
            txtSkapaLösenord.Name = "txtSkapaLösenord";
            txtSkapaLösenord.Size = new Size(111, 20);
            txtSkapaLösenord.TabIndex = 8;
            txtSkapaLösenord.Text = "Skapa lösenord";
            // 
            // SkapaKonto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSkapaLösenord);
            Controls.Add(txtMejladress);
            Controls.Add(txtEfternamn);
            Controls.Add(txtFörnamn);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(btnSkapaKonto);
            Name = "SkapaKonto";
            Text = "SkapaKonto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSkapaKonto;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label txtFörnamn;
        private Label txtEfternamn;
        private Label txtMejladress;
        private Label txtSkapaLösenord;
    }
}