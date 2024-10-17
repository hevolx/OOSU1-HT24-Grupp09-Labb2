namespace HyraFordon.WinformsGUI
{
    partial class personUppgifterKundForm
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
            namnUppgifterLabel = new Label();
            inloggadStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadMeddelandeLabel = new ToolStripStatusLabel();
            mejlAdressUppgifterLabel = new Label();
            accessUppgifterLabel = new Label();
            huvudMenyLabel = new Label();
            inloggadStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // namnUppgifterLabel
            // 
            namnUppgifterLabel.AutoSize = true;
            namnUppgifterLabel.Location = new Point(185, 167);
            namnUppgifterLabel.Margin = new Padding(2, 0, 2, 0);
            namnUppgifterLabel.Name = "namnUppgifterLabel";
            namnUppgifterLabel.Size = new Size(79, 32);
            namnUppgifterLabel.TabIndex = 0;
            namnUppgifterLabel.Text = "Namn";
            // 
            // inloggadStatusStrip
            // 
            inloggadStatusStrip.ImageScalingSize = new Size(20, 20);
            inloggadStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadMeddelandeLabel });
            inloggadStatusStrip.Location = new Point(0, 412);
            inloggadStatusStrip.Name = "inloggadStatusStrip";
            inloggadStatusStrip.Padding = new Padding(1, 0, 10, 0);
            inloggadStatusStrip.Size = new Size(778, 32);
            inloggadStatusStrip.TabIndex = 7;
            inloggadStatusStrip.Text = "statusStrip";
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(128, 25);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadMeddelandeLabel
            // 
            inloggadMeddelandeLabel.Name = "inloggadMeddelandeLabel";
            inloggadMeddelandeLabel.Size = new Size(0, 25);
            // 
            // mejlAdressUppgifterLabel
            // 
            mejlAdressUppgifterLabel.AutoSize = true;
            mejlAdressUppgifterLabel.Location = new Point(185, 215);
            mejlAdressUppgifterLabel.Margin = new Padding(2, 0, 2, 0);
            mejlAdressUppgifterLabel.Name = "mejlAdressUppgifterLabel";
            mejlAdressUppgifterLabel.Size = new Size(128, 32);
            mejlAdressUppgifterLabel.TabIndex = 8;
            mejlAdressUppgifterLabel.Text = "Mejladress";
            // 
            // accessUppgifterLabel
            // 
            accessUppgifterLabel.AutoSize = true;
            accessUppgifterLabel.Location = new Point(185, 262);
            accessUppgifterLabel.Margin = new Padding(2, 0, 2, 0);
            accessUppgifterLabel.Name = "accessUppgifterLabel";
            accessUppgifterLabel.Size = new Size(84, 32);
            accessUppgifterLabel.TabIndex = 9;
            accessUppgifterLabel.Text = "Access";
            // 
            // huvudMenyLabel
            // 
            huvudMenyLabel.AutoSize = true;
            huvudMenyLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            huvudMenyLabel.Location = new Point(185, 77);
            huvudMenyLabel.Margin = new Padding(2, 0, 2, 0);
            huvudMenyLabel.Name = "huvudMenyLabel";
            huvudMenyLabel.Size = new Size(433, 48);
            huvudMenyLabel.TabIndex = 11;
            huvudMenyLabel.Text = "- Dina personuppgifter -";
            // 
            // personUppgifterKundForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 444);
            Controls.Add(huvudMenyLabel);
            Controls.Add(accessUppgifterLabel);
            Controls.Add(mejlAdressUppgifterLabel);
            Controls.Add(inloggadStatusStrip);
            Controls.Add(namnUppgifterLabel);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "personUppgifterKundForm";
            Text = "Dina personuppgifter";
            inloggadStatusStrip.ResumeLayout(false);
            inloggadStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label namnUppgifterLabel;
        private StatusStrip inloggadStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadMeddelandeLabel;
        private Label mejlAdressUppgifterLabel;
        private Label accessUppgifterLabel;
        private Label huvudMenyLabel;
    }
}