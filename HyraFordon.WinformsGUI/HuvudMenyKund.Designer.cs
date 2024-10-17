namespace HyraFordon.WinformsGUI
{
    partial class huvudMenyKundForm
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
            huvudMenyLabel = new Label();
            åkhistorikButton = new Button();
            hyraFordonButton = new Button();
            visaPersonuppgifterButton = new Button();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadKundLabel = new ToolStripStatusLabel();
            kundStatusStrip = new StatusStrip();
            kundStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            huvudMenyLabel.Location = new Point(310, 135);
            huvudMenyLabel.Margin = new Padding(2, 0, 2, 0);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(187, 32);
            huvudMenyLabel.TabIndex = 0;
            huvudMenyLabel.Text = "- Huvudmeny -";
            // 
            // åkhistorikButton
            // 
            åkhistorikButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            åkhistorikButton.Location = new Point(310, 260);
            åkhistorikButton.Margin = new Padding(2, 2, 2, 2);
            åkhistorikButton.Name = "åkhistorikButton";
            åkhistorikButton.Size = new Size(180, 40);
            åkhistorikButton.TabIndex = 3;
            åkhistorikButton.Text = "Visa åkhistorik";
            åkhistorikButton.UseVisualStyleBackColor = true;
            åkhistorikButton.Click += btnVisaHyreshistorik;
            // 
            // hyraFordonButton
            // 
            hyraFordonButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            hyraFordonButton.Location = new Point(310, 170);
            hyraFordonButton.Margin = new Padding(2, 2, 2, 2);
            hyraFordonButton.Name = "hyraFordonButton";
            hyraFordonButton.Size = new Size(180, 40);
            hyraFordonButton.TabIndex = 1;
            hyraFordonButton.Text = "Hyra fordon";
            hyraFordonButton.UseVisualStyleBackColor = true;
            hyraFordonButton.Click += hyraFordonButton_Click;
            // 
            // visaPersonuppgifterButton
            // 
            visaPersonuppgifterButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            visaPersonuppgifterButton.Location = new Point(310, 215);
            visaPersonuppgifterButton.Margin = new Padding(2, 2, 2, 2);
            visaPersonuppgifterButton.Name = "visaPersonuppgifterButton";
            visaPersonuppgifterButton.Size = new Size(180, 40);
            visaPersonuppgifterButton.TabIndex = 2;
            visaPersonuppgifterButton.Text = "Dina personuppgifter";
            visaPersonuppgifterButton.UseVisualStyleBackColor = true;
            visaPersonuppgifterButton.Click += visaPersonuppgifterButton_Click;
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(83, 17);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadKundLabel
            // 
            inloggadKundLabel.Name = "inloggadKundLabel";
            inloggadKundLabel.Size = new Size(0, 17);
            // 
            // kundStatusStrip
            // 
            kundStatusStrip.ImageScalingSize = new Size(20, 20);
            kundStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadKundLabel });
            kundStatusStrip.Location = new Point(0, 439);
            kundStatusStrip.Name = "kundStatusStrip";
            kundStatusStrip.Padding = new Padding(1, 0, 10, 0);
            kundStatusStrip.Size = new Size(784, 22);
            kundStatusStrip.TabIndex = 6;
            kundStatusStrip.Text = "statusStrip";
            // 
            // huvudMenyKundForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(kundStatusStrip);
            Controls.Add(huvudMenyLabel);
            Controls.Add(åkhistorikButton);
            Controls.Add(visaPersonuppgifterButton);
            Controls.Add(hyraFordonButton);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "huvudMenyKundForm";
            Text = "Huvudmeny (Kund)";
            kundStatusStrip.ResumeLayout(false);
            kundStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label huvudMenyLabel;
        private Button åkhistorikButton;
        private Button hyraFordonButton;
        private Button visaPersonuppgifterButton;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadKundLabel;
        private StatusStrip kundStatusStrip;
    }
}