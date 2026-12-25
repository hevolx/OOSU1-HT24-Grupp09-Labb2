namespace WinformsGUI
{
    partial class CreateVehicle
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
            typeTextLabel = new Label();
            batteryLevelTextLabel = new Label();
            statusTextLabel = new Label();
            stationTextLabel = new Label();
            typeComboBox = new ComboBox();
            statusComboBox = new ComboBox();
            stationComboBox = new ComboBox();
            batteryLevelTextBox = new TextBox();
            addVehicleButton = new Button();
            SuspendLayout();
            // 
            // typTextLabel
            // 
            typeTextLabel.AutoSize = true;
            typeTextLabel.Location = new Point(160, 150);
            typeTextLabel.Name = "typeTextLabel";
            typeTextLabel.Size = new Size(68, 21);
            typeTextLabel.TabIndex = 0;
            typeTextLabel.Text = "Välj typ: ";
            // 
            // batteriNivåTextLabel
            // 
            batteryLevelTextLabel.AutoSize = true;
            batteryLevelTextLabel.Location = new Point(137, 187);
            batteryLevelTextLabel.Name = "batteryLevelTextLabel";
            batteryLevelTextLabel.Size = new Size(91, 21);
            batteryLevelTextLabel.TabIndex = 1;
            batteryLevelTextLabel.Text = "Batterinivå: ";
            // 
            // statusTextLabel
            // 
            statusTextLabel.AutoSize = true;
            statusTextLabel.Location = new Point(141, 225);
            statusTextLabel.Name = "statusTextLabel";
            statusTextLabel.Size = new Size(87, 21);
            statusTextLabel.TabIndex = 2;
            statusTextLabel.Text = "Välj status: ";
            // 
            // stationTextLabel
            // 
            stationTextLabel.AutoSize = true;
            stationTextLabel.Location = new Point(135, 260);
            stationTextLabel.Name = "stationTextLabel";
            stationTextLabel.Size = new Size(93, 21);
            stationTextLabel.TabIndex = 3;
            stationTextLabel.Text = "Välj station: ";
            // 
            // typComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Location = new Point(232, 146);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(224, 29);
            typeComboBox.TabIndex = 2;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Location = new Point(232, 221);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(224, 29);
            statusComboBox.TabIndex = 4;
            // 
            // stationComboBox
            // 
            stationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            stationComboBox.FormattingEnabled = true;
            stationComboBox.Location = new Point(232, 257);
            stationComboBox.Name = "stationComboBox";
            stationComboBox.Size = new Size(224, 29);
            stationComboBox.TabIndex = 5;
            // 
            // batteriNivåTextBox
            // 
            batteryLevelTextBox.Location = new Point(232, 183);
            batteryLevelTextBox.Name = "batteryLevelTextBox";
            batteryLevelTextBox.PlaceholderText = "Ange batterinivå (0-100)";
            batteryLevelTextBox.Size = new Size(224, 29);
            batteryLevelTextBox.TabIndex = 3;
            // 
            // läggTillFordonButton
            // 
            addVehicleButton.Font = new Font("Segoe UI", 12F);
            addVehicleButton.Location = new Point(476, 197);
            addVehicleButton.Margin = new Padding(2);
            addVehicleButton.Name = "addVehicleButton";
            addVehicleButton.Size = new Size(180, 40);
            addVehicleButton.TabIndex = 1;
            addVehicleButton.Text = "Lägg till fordon";
            addVehicleButton.UseVisualStyleBackColor = true;
            addVehicleButton.Click += addVehicleButton_Click;
            // 
            // SkapaFordon
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(addVehicleButton);
            Controls.Add(batteryLevelTextBox);
            Controls.Add(stationComboBox);
            Controls.Add(statusComboBox);
            Controls.Add(typeComboBox);
            Controls.Add(stationTextLabel);
            Controls.Add(statusTextLabel);
            Controls.Add(batteryLevelTextLabel);
            Controls.Add(typeTextLabel);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "CreateVehicle";
            Text = "SkapaFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label typeTextLabel;
        private Label batteryLevelTextLabel;
        private Label statusTextLabel;
        private Label stationTextLabel;
        private ComboBox typeComboBox;
        private ComboBox statusComboBox;
        private ComboBox stationComboBox;
        private TextBox batteryLevelTextBox;
        private Button addVehicleButton;
    }
}