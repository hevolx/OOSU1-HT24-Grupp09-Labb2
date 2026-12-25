namespace WinformsGUI
{
    partial class VehicleMenu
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
            listBoxVehicles = new ListBox();
            rentButton = new Button();
            endRentalButton = new Button();
            mainMenuLabel = new Label();
            adminLabel = new Label();
            SuspendLayout();
            // 
            // listBoxFordon
            // 
            listBoxVehicles.FormattingEnabled = true;
            listBoxVehicles.ItemHeight = 21;
            listBoxVehicles.Location = new Point(50, 65);
            listBoxVehicles.Name = "listBoxVehicles";
            listBoxVehicles.Size = new Size(680, 214);
            listBoxVehicles.TabIndex = 0;
            // 
            // hyrButton
            // 
            rentButton.Location = new Point(198, 394);
            rentButton.Name = "rentButton";
            rentButton.Size = new Size(179, 40);
            rentButton.TabIndex = 1;
            rentButton.Text = "Hyr";
            rentButton.UseVisualStyleBackColor = true;
            rentButton.Click += rentButton_Click;
            // 
            // avslutaHyrningButton
            // 
            endRentalButton.Location = new Point(418, 394);
            endRentalButton.Name = "endRentalButton";
            endRentalButton.Size = new Size(180, 40);
            endRentalButton.TabIndex = 2;
            endRentalButton.Text = "Avsluta hyrning";
            endRentalButton.UseVisualStyleBackColor = true;
            endRentalButton.Click += endRentalButton_Click;
            // 
            // huvudMenyLabel
            // 
            mainMenuLabel.AutoSize = true;
            mainMenuLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mainMenuLabel.Location = new Point(320, 6);
            mainMenuLabel.Margin = new Padding(2, 0, 2, 0);
            mainMenuLabel.Name = "mainMenuLabel";
            mainMenuLabel.Size = new Size(175, 32);
            mainMenuLabel.TabIndex = 9;
            mainMenuLabel.Text = "- Välj fordon -";
            // 
            // adminLabel
            // 
            adminLabel.AutoSize = true;
            adminLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            adminLabel.Location = new Point(364, 38);
            adminLabel.Margin = new Padding(2, 0, 2, 0);
            adminLabel.Name = "adminLabel";
            adminLabel.Size = new Size(82, 25);
            adminLabel.TabIndex = 14;
            adminLabel.Text = "att hyra";
            adminLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // FordonMeny
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
            Controls.Add(mainMenuLabel);
            Controls.Add(endRentalButton);
            Controls.Add(rentButton);
            Controls.Add(listBoxVehicles);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "VehicleMenu";
            Text = "FordonMeny";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxVehicles;
        private Button rentButton;
        private Button endRentalButton;
        private Label mainMenuLabel;
        private Label adminLabel;
    }
}