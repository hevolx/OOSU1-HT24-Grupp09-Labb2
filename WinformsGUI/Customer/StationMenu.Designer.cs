namespace WinformsGUI
{
    partial class StationMenu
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
            btnShowVehicles = new Button();
            listBoxStation = new ListBox();
            mainMenuLabel = new Label();
            adminLabel = new Label();
            SuspendLayout();
            // 
            // btnVisaFordon
            // 
            btnShowVehicles.Location = new Point(593, 170);
            btnShowVehicles.Margin = new Padding(4, 3, 4, 3);
            btnShowVehicles.Name = "btnShowVehicles";
            btnShowVehicles.Size = new Size(180, 40);
            btnShowVehicles.TabIndex = 5;
            btnShowVehicles.Text = "Välj station";
            btnShowVehicles.UseVisualStyleBackColor = true;
            btnShowVehicles.Click += btnShowVehicles_Click;
            // 
            // listBoxStation
            // 
            listBoxStation.FormattingEnabled = true;
            listBoxStation.ItemHeight = 21;
            listBoxStation.Location = new Point(50, 60);
            listBoxStation.Margin = new Padding(4);
            listBoxStation.Name = "listBoxStation";
            listBoxStation.Size = new Size(520, 214);
            listBoxStation.TabIndex = 6;
            // 
            // huvudMenyLabel
            // 
            mainMenuLabel.AutoSize = true;
            mainMenuLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mainMenuLabel.Location = new Point(593, 60);
            mainMenuLabel.Margin = new Padding(2, 0, 2, 0);
            mainMenuLabel.Name = "mainMenuLabel";
            mainMenuLabel.Size = new Size(175, 32);
            mainMenuLabel.TabIndex = 10;
            mainMenuLabel.Text = "- Välj station -";
            // 
            // adminLabel
            // 
            adminLabel.AutoSize = true;
            adminLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            adminLabel.Location = new Point(617, 92);
            adminLabel.Margin = new Padding(2, 0, 2, 0);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(130, 25);
            adminLabel.TabIndex = 15;
            adminLabel.Text = "att hyra ifrån";
            adminLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // StationMeny
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
            Controls.Add(mainMenuLabel);
            Controls.Add(listBoxStation);
            Controls.Add(btnShowVehicles);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "StationMenu";
            Text = "StationMeny";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnShowVehicles;
        private ListBox listBoxStation;
        private Label mainMenuLabel;
        private Label adminLabel;
    }
}