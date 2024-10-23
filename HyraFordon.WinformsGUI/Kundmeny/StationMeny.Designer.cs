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
            huvudMenyLabel = new Label();
            adminLabel = new Label();
            inloggadStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // btnVisaFordon
            // 
            btnVisaFordon.Location = new Point(593, 170);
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
            listBoxStation.ItemHeight = 21;
            listBoxStation.Location = new Point(50, 60);
            listBoxStation.Margin = new Padding(4);
            listBoxStation.Name = "listBoxStation";
            listBoxStation.Size = new Size(520, 214);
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
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            huvudMenyLabel.Location = new Point(593, 60);
            huvudMenyLabel.Margin = new Padding(2, 0, 2, 0);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(175, 32);
            huvudMenyLabel.TabIndex = 10;
            huvudMenyLabel.Text = "- Välj station -";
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
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(adminLabel);
            Controls.Add(huvudMenyLabel);
            Controls.Add(inloggadStatusStrip);
            Controls.Add(listBoxStation);
            Controls.Add(btnVisaFordon);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "StationMeny";
            Text = "StationMeny";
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
        private Label huvudMenyLabel;
        private Label adminLabel;
    }
}