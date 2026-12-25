namespace WinformsGUI
{
    partial class CustomerMainMenu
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
            mainMenuLabel = new Label();
            rideHistoryButton = new Button();
            rentVehicleButton = new Button();
            showPersonalInfoButton = new Button();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            mainMenuLabel.AutoSize = true;
            mainMenuLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mainMenuLabel.Location = new Point(307, 127);
            mainMenuLabel.Margin = new Padding(2, 0, 2, 0);
            mainMenuLabel.Name = "mainMenuLabel";
            mainMenuLabel.Size = new Size(187, 32);
            mainMenuLabel.TabIndex = 0;
            mainMenuLabel.Text = "- Huvudmeny -";
            // 
            // åkhistorikButton
            // 
            rideHistoryButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rideHistoryButton.Location = new Point(310, 260);
            rideHistoryButton.Margin = new Padding(2);
            rideHistoryButton.Name = "rideHistoryButton";
            rideHistoryButton.Size = new Size(180, 40);
            rideHistoryButton.TabIndex = 3;
            rideHistoryButton.Text = "Visa åkhistorik";
            rideHistoryButton.UseVisualStyleBackColor = true;
            rideHistoryButton.Click += showRentalHistoryButton;
            // 
            // hyraFordonButton
            // 
            rentVehicleButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rentVehicleButton.Location = new Point(310, 170);
            rentVehicleButton.Margin = new Padding(2);
            rentVehicleButton.Name = "rentVehicleButton";
            rentVehicleButton.Size = new Size(180, 40);
            rentVehicleButton.TabIndex = 1;
            rentVehicleButton.Text = "Hyra fordon";
            rentVehicleButton.UseVisualStyleBackColor = true;
            rentVehicleButton.Click += rentVehicleButton_Click;
            // 
            // visaPersonuppgifterButton
            // 
            showPersonalInfoButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            showPersonalInfoButton.Location = new Point(310, 215);
            showPersonalInfoButton.Margin = new Padding(2);
            showPersonalInfoButton.Name = "showPersonalInfoButton";
            showPersonalInfoButton.Size = new Size(180, 40);
            showPersonalInfoButton.TabIndex = 2;
            showPersonalInfoButton.Text = "Dina personuppgifter";
            showPersonalInfoButton.UseVisualStyleBackColor = true;
            showPersonalInfoButton.Click += showPersonalInfoButton_Click;
            // 
            // HuvudMenyKund
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(mainMenuLabel);
            Controls.Add(rideHistoryButton);
            Controls.Add(showPersonalInfoButton);
            Controls.Add(rentVehicleButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "CustomerMainMenu";
            Text = "Huvudmeny (Kund)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label mainMenuLabel;
        private Button rideHistoryButton;
        private Button rentVehicleButton;
        private Button showPersonalInfoButton;
    }
}