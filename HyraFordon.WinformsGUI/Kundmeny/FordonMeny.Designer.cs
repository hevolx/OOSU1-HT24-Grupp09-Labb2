namespace HyraFordon.WinformsGUI
{
    partial class FordonMeny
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
            listBoxFordon = new ListBox();
            btnHyr = new Button();
            btnAvslutaHyrning = new Button();
            inloggadStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadMeddelandeLabel = new ToolStripStatusLabel();
            inloggadStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // listBoxFordon
            // 
            listBoxFordon.FormattingEnabled = true;
            listBoxFordon.ItemHeight = 28;
            listBoxFordon.Location = new Point(115, 55);
            listBoxFordon.Name = "listBoxFordon";
            listBoxFordon.Size = new Size(550, 256);
            listBoxFordon.TabIndex = 0;
            // 
            // btnHyr
            // 
            btnHyr.Location = new Point(150, 360);
            btnHyr.Name = "btnHyr";
            btnHyr.Size = new Size(179, 40);
            btnHyr.TabIndex = 1;
            btnHyr.Text = "Hyr";
            btnHyr.UseVisualStyleBackColor = true;
            btnHyr.Click += btnHyr_Click;
            // 
            // btnAvslutaHyrning
            // 
            btnAvslutaHyrning.Location = new Point(450, 360);
            btnAvslutaHyrning.Name = "btnAvslutaHyrning";
            btnAvslutaHyrning.Size = new Size(180, 40);
            btnAvslutaHyrning.TabIndex = 2;
            btnAvslutaHyrning.Text = "Avsluta hyrning";
            btnAvslutaHyrning.UseVisualStyleBackColor = true;
            btnAvslutaHyrning.Click += btnAvslutaHyrning_Click;
            // 
            // inloggadStatusStrip
            // 
            inloggadStatusStrip.ImageScalingSize = new Size(20, 20);
            inloggadStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadMeddelandeLabel });
            inloggadStatusStrip.Location = new Point(0, 516);
            inloggadStatusStrip.Name = "inloggadStatusStrip";
            inloggadStatusStrip.Padding = new Padding(1, 0, 18, 0);
            inloggadStatusStrip.Size = new Size(960, 26);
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
            // FordonMeny
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 542);
            Controls.Add(inloggadStatusStrip);
            Controls.Add(btnAvslutaHyrning);
            Controls.Add(btnHyr);
            Controls.Add(listBoxFordon);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FordonMeny";
            Text = "FordonMeny";
            inloggadStatusStrip.ResumeLayout(false);
            inloggadStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxFordon;
        private Button btnHyr;
        private Button btnAvslutaHyrning;
        private StatusStrip inloggadStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadMeddelandeLabel;
    }
}