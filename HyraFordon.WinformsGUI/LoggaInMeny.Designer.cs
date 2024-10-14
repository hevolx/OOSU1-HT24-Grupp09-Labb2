namespace HyraFordon.WinformsGUI
{
    partial class LoggaInMeny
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
            SuspendLayout();
            // 
            // registreraKonto
            // 
            registreraKonto.Location = new Point(293, 270);
            registreraKonto.Name = "registreraKonto";
            registreraKonto.Size = new Size(127, 38);
            registreraKonto.TabIndex = 18;
            registreraKonto.Text = "Registrera";
            registreraKonto.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(275, 225);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(166, 35);
            textBox4.TabIndex = 17;
            // 
            // lösenOrd
            // 
            lösenOrd.AutoSize = true;
            lösenOrd.Location = new Point(170, 228);
            lösenOrd.Name = "lösenOrd";
            lösenOrd.Size = new Size(98, 30);
            lösenOrd.TabIndex = 16;
            lösenOrd.Text = "Lösenord";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(275, 179);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(166, 35);
            textBox3.TabIndex = 15;
            // 
            // mejlAdress
            // 
            mejlAdress.AutoSize = true;
            mejlAdress.Location = new Point(155, 182);
            mejlAdress.Name = "mejlAdress";
            mejlAdress.Size = new Size(112, 30);
            mejlAdress.TabIndex = 14;
            mejlAdress.Text = "Mejladress";
            // 
            // LoggaInMeny
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(registreraKonto);
            Controls.Add(textBox4);
            Controls.Add(lösenOrd);
            Controls.Add(textBox3);
            Controls.Add(mejlAdress);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 6, 5, 6);
            Name = "LoggaInMeny";
            Text = "Logga in";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registreraKonto;
        private TextBox textBox4;
        private Label lösenOrd;
        private TextBox textBox3;
        private Label mejlAdress;
    }
}