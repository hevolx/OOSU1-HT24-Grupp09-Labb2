namespace HyraFordon.WinformsGUI
{
    partial class SkapaFordon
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
            typTextLabel = new Label();
            batteriNivåTextLabel = new Label();
            statusTextLabel = new Label();
            stationTextLabel = new Label();
            typComboBox = new ComboBox();
            statusComboBox = new ComboBox();
            stationComboBox = new ComboBox();
            batteriNivåTextBox = new TextBox();
            läggTillFordonButton = new Button();
            SuspendLayout();
            // 
            // typTextLabel
            // 
            typTextLabel.AutoSize = true;
            typTextLabel.Location = new Point(160, 150);
            typTextLabel.Name = "typTextLabel";
            typTextLabel.Size = new Size(68, 21);
            typTextLabel.TabIndex = 0;
            typTextLabel.Text = "Välj typ: ";
            // 
            // batteriNivåTextLabel
            // 
            batteriNivåTextLabel.AutoSize = true;
            batteriNivåTextLabel.Location = new Point(137, 187);
            batteriNivåTextLabel.Name = "batteriNivåTextLabel";
            batteriNivåTextLabel.Size = new Size(91, 21);
            batteriNivåTextLabel.TabIndex = 1;
            batteriNivåTextLabel.Text = "Batterinivå: ";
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
            typComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typComboBox.FormattingEnabled = true;
            typComboBox.Location = new Point(232, 146);
            typComboBox.Name = "typComboBox";
            typComboBox.Size = new Size(224, 29);
            typComboBox.TabIndex = 2;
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
            batteriNivåTextBox.Location = new Point(232, 183);
            batteriNivåTextBox.Name = "batteriNivåTextBox";
            batteriNivåTextBox.PlaceholderText = "Ange batterinivå (0-100)";
            batteriNivåTextBox.Size = new Size(224, 29);
            batteriNivåTextBox.TabIndex = 3;
            // 
            // läggTillFordonButton
            // 
            läggTillFordonButton.Font = new Font("Segoe UI", 12F);
            läggTillFordonButton.Location = new Point(476, 197);
            läggTillFordonButton.Margin = new Padding(2);
            läggTillFordonButton.Name = "läggTillFordonButton";
            läggTillFordonButton.Size = new Size(180, 40);
            läggTillFordonButton.TabIndex = 1;
            läggTillFordonButton.Text = "Lägg till fordon";
            läggTillFordonButton.UseVisualStyleBackColor = true;
            läggTillFordonButton.Click += läggTillFordonButton_Click;
            // 
            // SkapaFordon
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(läggTillFordonButton);
            Controls.Add(batteriNivåTextBox);
            Controls.Add(stationComboBox);
            Controls.Add(statusComboBox);
            Controls.Add(typComboBox);
            Controls.Add(stationTextLabel);
            Controls.Add(statusTextLabel);
            Controls.Add(batteriNivåTextLabel);
            Controls.Add(typTextLabel);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "SkapaFordon";
            Text = "SkapaFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label typTextLabel;
        private Label batteriNivåTextLabel;
        private Label statusTextLabel;
        private Label stationTextLabel;
        private ComboBox typComboBox;
        private ComboBox statusComboBox;
        private ComboBox stationComboBox;
        private TextBox batteriNivåTextBox;
        private Button läggTillFordonButton;
    }
}