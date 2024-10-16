namespace HyraFordon.WinformsGUI.KundVy.HyraFordon
{
    partial class visaStationerForm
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
            tillVisaFordonButton = new Button();
            numericUpDown1 = new NumericUpDown();
            stationerListBox = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // tillVisaFordonButton
            // 
            tillVisaFordonButton.Location = new Point(588, 408);
            tillVisaFordonButton.Name = "tillVisaFordonButton";
            tillVisaFordonButton.Size = new Size(84, 41);
            tillVisaFordonButton.TabIndex = 1;
            tillVisaFordonButton.Text = "->";
            tillVisaFordonButton.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(588, 366);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(84, 36);
            numericUpDown1.TabIndex = 0;
            // 
            // stationerListBox
            // 
            stationerListBox.FormattingEnabled = true;
            stationerListBox.ItemHeight = 30;
            stationerListBox.Location = new Point(222, 186);
            stationerListBox.Name = "stationerListBox";
            stationerListBox.Size = new Size(240, 94);
            stationerListBox.TabIndex = 2;
            // 
            // visaStationerForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(stationerListBox);
            Controls.Add(tillVisaFordonButton);
            Controls.Add(numericUpDown1);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "visaStationerForm";
            Text = "Välj station";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button tillVisaFordonButton;
        private NumericUpDown numericUpDown1;
        private ListBox stationerListBox;
    }
}