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
            btnVisaFordon = new Button();
            listBoxStation = new ListBox();
            inloggadStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadMeddelandeLabel = new ToolStripStatusLabel();
            inloggadStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // btnVisaFordon
            // 
            btnVisaFordon.Location = new Point(310, 360);
            btnVisaFordon.Margin = new Padding(4, 3, 4, 3);
            btnVisaFordon.Name = "btnVisaFordon";
            btnVisaFordon.Size = new Size(180, 40);
            btnVisaFordon.TabIndex = 5;
            btnVisaFordon.Text = "Välj station";
            btnVisaFordon.UseVisualStyleBackColor = true;
            btnVisaFordon.Click += btnVisaFordon_Click;
            // 
            // listBoxStation
            // 
            listBoxStation.FormattingEnabled = true;
            listBoxStation.ItemHeight = 28;
            listBoxStation.Location = new Point(115, 55);
            listBoxStation.Margin = new Padding(4);
            listBoxStation.Name = "listBoxStation";
            listBoxStation.Size = new Size(294, 172);
            listBoxStation.TabIndex = 6;
            // 
            // inloggadStatusStrip
            // 
            inloggadStatusStrip.ImageScalingSize = new Size(20, 20);
            inloggadStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadMeddelandeLabel });
            inloggadStatusStrip.Location = new Point(0, 435);
            inloggadStatusStrip.Name = "inloggadStatusStrip";
            inloggadStatusStrip.Padding = new Padding(1, 0, 18, 0);
            inloggadStatusStrip.Size = new Size(784, 26);
            inloggadStatusStrip.TabIndex = 8;
            inloggadStatusStrip.Text = "statusStrip";
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(104, 20);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadMeddelandeLabel
            // 
            inloggadMeddelandeLabel.Name = "inloggadMeddelandeLabel";
            inloggadMeddelandeLabel.Size = new Size(0, 20);
            // 
            // StationMeny
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(inloggadStatusStrip);
            Controls.Add(listBoxStation);
            Controls.Add(btnVisaFordon);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "StationMeny";
            Text = "StationMeny";
            Load += StationMeny_Load;
            inloggadStatusStrip.ResumeLayout(false);
            inloggadStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnVisaFordon;
        private ListBox listBoxStation;
        private StatusStrip inloggadStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadMeddelandeLabel;
    }
}