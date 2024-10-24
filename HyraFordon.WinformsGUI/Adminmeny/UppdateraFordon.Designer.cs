namespace HyraFordon.WinformsGUI
{
    partial class UppdateraFordon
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
            uppdateraFordonButton = new Button();
            batteriNivåTextBox = new TextBox();
            stationComboBox = new ComboBox();
            statusComboBox = new ComboBox();
            typComboBox = new ComboBox();
            stationTextLabel = new Label();
            statusTextLabel = new Label();
            batteriNivåTextLabel = new Label();
            typTextLabel = new Label();
            SuspendLayout();
            // 
            // uppdateraFordonButton
            // 
            uppdateraFordonButton.Font = new Font("Segoe UI", 12F);
            uppdateraFordonButton.Location = new Point(473, 211);
            uppdateraFordonButton.Margin = new Padding(2);
            uppdateraFordonButton.Name = "uppdateraFordonButton";
            uppdateraFordonButton.Size = new Size(180, 40);
            uppdateraFordonButton.TabIndex = 1;
            uppdateraFordonButton.Text = "Uppdatera fordon";
            uppdateraFordonButton.UseVisualStyleBackColor = true;
            uppdateraFordonButton.Click += uppdateraFordonButton_Click;
            // 
            // batteriNivåTextBox
            // 
            batteriNivåTextBox.Location = new Point(229, 197);
            batteriNivåTextBox.Name = "batteriNivåTextBox";
            batteriNivåTextBox.PlaceholderText = "Ange batterinivå (0-100)";
            batteriNivåTextBox.Size = new Size(224, 29);
            batteriNivåTextBox.TabIndex = 3;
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
            typComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typComboBox.FormattingEnabled = true;
            typComboBox.Location = new Point(229, 160);
            typComboBox.Name = "typComboBox";
            typComboBox.Size = new Size(224, 29);
            typComboBox.TabIndex = 2;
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
            batteriNivåTextLabel.AutoSize = true;
            batteriNivåTextLabel.Location = new Point(134, 201);
            batteriNivåTextLabel.Name = "batteriNivåTextLabel";
            batteriNivåTextLabel.Size = new Size(91, 21);
            batteriNivåTextLabel.TabIndex = 16;
            batteriNivåTextLabel.Text = "Batterinivå: ";
            // 
            // typTextLabel
            // 
            typTextLabel.AutoSize = true;
            typTextLabel.Location = new Point(157, 164);
            typTextLabel.Name = "typTextLabel";
            typTextLabel.Size = new Size(68, 21);
            typTextLabel.TabIndex = 15;
            typTextLabel.Text = "Välj typ: ";
            // 
            // UppdateraFordon
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(uppdateraFordonButton);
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
            Name = "UppdateraFordon";
            Text = "UppdateraFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button uppdateraFordonButton;
        private TextBox batteriNivåTextBox;
        private ComboBox stationComboBox;
        private ComboBox statusComboBox;
        private ComboBox typComboBox;
        private Label stationTextLabel;
        private Label statusTextLabel;
        private Label batteriNivåTextLabel;
        private Label typTextLabel;
    }
}