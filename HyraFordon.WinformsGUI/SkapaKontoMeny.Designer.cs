namespace HyraFordon.WinformsGUI
{
    partial class SkapaKontoMeny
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
            registreraKonto = new Button();
            textBox4 = new TextBox();
            lösenOrd = new Label();
            textBox3 = new TextBox();
            mejlAdress = new Label();
            textBox1 = new TextBox();
            efterNamn = new Label();
            textBox2 = new TextBox();
            förNamn = new Label();
            SuspendLayout();
            // 
            // registreraKonto
            // 
            registreraKonto.Location = new Point(308, 269);
            registreraKonto.Name = "registreraKonto";
            registreraKonto.Size = new Size(127, 38);
            registreraKonto.TabIndex = 23;
            registreraKonto.Text = "Registrera";
            registreraKonto.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(290, 224);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(166, 36);
            textBox4.TabIndex = 22;
            // 
            // lösenOrd
            // 
            lösenOrd.AutoSize = true;
            lösenOrd.Location = new Point(185, 227);
            lösenOrd.Name = "lösenOrd";
            lösenOrd.Size = new Size(103, 30);
            lösenOrd.TabIndex = 21;
            lösenOrd.Text = "Lösenord";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(290, 178);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(166, 36);
            textBox3.TabIndex = 20;
            // 
            // mejlAdress
            // 
            mejlAdress.AutoSize = true;
            mejlAdress.Location = new Point(170, 181);
            mejlAdress.Name = "mejlAdress";
            mejlAdress.Size = new Size(117, 30);
            mejlAdress.TabIndex = 19;
            mejlAdress.Text = "Mejladress";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(290, 131);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(166, 36);
            textBox1.TabIndex = 27;
            // 
            // efterNamn
            // 
            efterNamn.AutoSize = true;
            efterNamn.Location = new Point(176, 134);
            efterNamn.Name = "efterNamn";
            efterNamn.Size = new Size(112, 30);
            efterNamn.TabIndex = 26;
            efterNamn.Text = "Efternamn";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(290, 85);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(166, 36);
            textBox2.TabIndex = 25;
            // 
            // förNamn
            // 
            förNamn.AutoSize = true;
            förNamn.Location = new Point(189, 88);
            förNamn.Name = "förNamn";
            förNamn.Size = new Size(99, 30);
            förNamn.TabIndex = 24;
            förNamn.Text = "Förnamn";
            // 
            // SkapaKontoMeny
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(textBox1);
            Controls.Add(efterNamn);
            Controls.Add(textBox2);
            Controls.Add(förNamn);
            Controls.Add(registreraKonto);
            Controls.Add(textBox4);
            Controls.Add(lösenOrd);
            Controls.Add(textBox3);
            Controls.Add(mejlAdress);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(6, 6, 6, 6);
            Name = "SkapaKontoMeny";
            Text = "Skapa konto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registreraKonto;
        private TextBox textBox4;
        private Label lösenOrd;
        private TextBox textBox3;
        private Label mejlAdress;
        private TextBox textBox1;
        private Label efterNamn;
        private TextBox textBox2;
        private Label förNamn;
    }
}