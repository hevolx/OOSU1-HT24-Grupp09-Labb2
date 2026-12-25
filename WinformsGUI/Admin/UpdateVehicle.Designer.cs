namespace WinformsGUI
{
    partial class UpdateVehicle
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
            updateVehicleButton = new Button();
            batteryLevelTextBox = new TextBox();
            stationComboBox = new ComboBox();
            statusComboBox = new ComboBox();
            typeComboBox = new ComboBox();
            stationTextLabel = new Label();
            statusTextLabel = new Label();
            batteryLevelTextLabel = new Label();
            typeTextLabel = new Label();
            SuspendLayout();
            // 
            // uppdateraFordonButton
            // 
            updateVehicleButton.Font = new Font("Segoe UI", 12F);
            updateVehicleButton.Location = new Point(473, 211);
            updateVehicleButton.Margin = new Padding(2);
            updateVehicleButton.Name = "updateVehicleButton";
            updateVehicleButton.Size = new Size(180, 40);
            updateVehicleButton.TabIndex = 1;
            updateVehicleButton.Text = "Uppdatera fordon";
            updateVehicleButton.UseVisualStyleBackColor = true;
            updateVehicleButton.Click += updateVehicleButton_Click;
            // 
            // batteriNivåTextBox
            // 
            batteryLevelTextBox.Location = new Point(229, 197);
            batteryLevelTextBox.Name = "batteryLevelTextBox";
            batteryLevelTextBox.PlaceholderText = "Ange batterinivå (0-100)";
            batteryLevelTextBox.Size = new Size(224, 29);
            batteryLevelTextBox.TabIndex = 3;
            // 
            // stationComboBox
            // 
            stationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            stationComboBox.FormattingEnabled = true;
            stationComboBox.Location = new Point(229, 271);
            stationComboBox.Name = "stationComboBox";
            stationComboBox.Size = new Size(224, 29);
            stationComboBox.TabIndex = 5;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Location = new Point(229, 235);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(224, 29);
            statusComboBox.TabIndex = 4;
            // 
            // typComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Location = new Point(229, 160);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(224, 29);
            typeComboBox.TabIndex = 2;
            // 
            // stationTextLabel
            // 
            stationTextLabel.AutoSize = true;
            stationTextLabel.Location = new Point(132, 274);
            stationTextLabel.Name = "stationTextLabel";
            stationTextLabel.Size = new Size(93, 21);
            stationTextLabel.TabIndex = 18;
            stationTextLabel.Text = "Välj station: ";
            // 
            // statusTextLabel
            // 
            statusTextLabel.AutoSize = true;
            statusTextLabel.Location = new Point(138, 239);
            statusTextLabel.Name = "statusTextLabel";
            statusTextLabel.Size = new Size(87, 21);
            statusTextLabel.TabIndex = 17;
            statusTextLabel.Text = "Välj status: ";
            // 
            // batteriNivåTextLabel
            // 
            batteryLevelTextLabel.AutoSize = true;
            batteryLevelTextLabel.Location = new Point(134, 201);
            batteryLevelTextLabel.Name = "batteryLevelTextLabel";
            batteryLevelTextLabel.Size = new Size(91, 21);
            batteryLevelTextLabel.TabIndex = 16;
            batteryLevelTextLabel.Text = "Batterinivå: ";
            // 
            // typTextLabel
            // 
            typeTextLabel.AutoSize = true;
            typeTextLabel.Location = new Point(157, 164);
            typeTextLabel.Name = "typeTextLabel";
            typeTextLabel.Size = new Size(68, 21);
            typeTextLabel.TabIndex = 15;
            typeTextLabel.Text = "Välj typ: ";
            // 
            // UppdateraFordon
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(updateVehicleButton);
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
            Name = "UpdateVehicle";
            Text = "UppdateraFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button updateVehicleButton;
        private TextBox batteryLevelTextBox;
        private ComboBox stationComboBox;
        private ComboBox statusComboBox;
        private ComboBox typeComboBox;
        private Label stationTextLabel;
        private Label statusTextLabel;
        private Label batteryLevelTextLabel;
        private Label typeTextLabel;
    }
}