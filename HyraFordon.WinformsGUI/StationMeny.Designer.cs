namespace HyraFordon.WinformsGUI
{
    partial class StationMeny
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
            btnStation1 = new Button();
            btnStation2 = new Button();
            btnStation3 = new Button();
            txtValdStation = new TextBox();
            label1 = new Label();
            btnVisaFordon = new Button();
            SuspendLayout();
            // 
            // btnStation1
            // 
            btnStation1.Location = new Point(86, 100);
            btnStation1.Name = "btnStation1";
            btnStation1.Size = new Size(170, 29);
            btnStation1.TabIndex = 0;
            btnStation1.Text = "Station 1";
            btnStation1.UseVisualStyleBackColor = true;
            btnStation1.Click += btnStation1_Click;
            // 
            // btnStation2
            // 
            btnStation2.Location = new Point(304, 100);
            btnStation2.Name = "btnStation2";
            btnStation2.Size = new Size(170, 29);
            btnStation2.TabIndex = 1;
            btnStation2.Text = "Station 2";
            btnStation2.UseVisualStyleBackColor = true;
            btnStation2.Click += btnStation2_Click;
            // 
            // btnStation3
            // 
            btnStation3.Location = new Point(527, 100);
            btnStation3.Name = "btnStation3";
            btnStation3.Size = new Size(170, 29);
            btnStation3.TabIndex = 2;
            btnStation3.Text = "Station 3";
            btnStation3.UseVisualStyleBackColor = true;
            btnStation3.Click += btnStation3_Click;
            // 
            // txtValdStation
            // 
            txtValdStation.Location = new Point(331, 275);
            txtValdStation.Name = "txtValdStation";
            txtValdStation.Size = new Size(125, 27);
            txtValdStation.TabIndex = 3;
            txtValdStation.Click += txtValdStation_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(331, 252);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 4;
            label1.Text = "Välj station";
            // 
            // btnVisaFordon
            // 
            btnVisaFordon.Location = new Point(331, 328);
            btnVisaFordon.Name = "btnVisaFordon";
            btnVisaFordon.Size = new Size(125, 29);
            btnVisaFordon.TabIndex = 5;
            btnVisaFordon.Text = "Visa Fordon";
            btnVisaFordon.UseVisualStyleBackColor = true;
            btnVisaFordon.Click += btnVisaFordon_Click;
            // 
            // StationMeny
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVisaFordon);
            Controls.Add(label1);
            Controls.Add(txtValdStation);
            Controls.Add(btnStation3);
            Controls.Add(btnStation2);
            Controls.Add(btnStation1);
            Name = "StationMeny";
            Text = "StationMeny";
            Load += StationMeny_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStation1;
        private Button btnStation2;
        private Button btnStation3;
        private TextBox txtValdStation;
        private Label label1;
        private Button btnVisaFordon;
    }
}