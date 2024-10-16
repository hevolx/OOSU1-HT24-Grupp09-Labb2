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
            stationerListBox = new ListBox();
            SuspendLayout();
            // 
            // tillVisaFordonButton
            // 
            tillVisaFordonButton.Location = new Point(306, 395);
            tillVisaFordonButton.Name = "tillVisaFordonButton";
            tillVisaFordonButton.Size = new Size(84, 41);
            tillVisaFordonButton.TabIndex = 1;
            tillVisaFordonButton.Text = "->";
            tillVisaFordonButton.UseVisualStyleBackColor = true;
            tillVisaFordonButton.Click += tillVisaFordonButton_Click;
            // 
            // stationerListBox
            // 
            stationerListBox.FormattingEnabled = true;
            stationerListBox.ItemHeight = 30;
            stationerListBox.Location = new Point(44, 46);
            stationerListBox.Name = "stationerListBox";
            stationerListBox.Size = new Size(597, 334);
            stationerListBox.TabIndex = 2;
            // 
            // visaStationerForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(stationerListBox);
            Controls.Add(tillVisaFordonButton);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "visaStationerForm";
            Text = "Välj station";
            ResumeLayout(false);
        }

        #endregion
        private Button tillVisaFordonButton;
        private ListBox stationerListBox;
    }
}