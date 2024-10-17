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
            personUppgifterLabel = new Label();
            inloggadStatusStrip = new StatusStrip();
            inloggadTextLabel = new ToolStripStatusLabel();
            inloggadMeddelandeLabel = new ToolStripStatusLabel();
            inloggadStatusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // personUppgifterLabel
            // 
            personUppgifterLabel.AutoSize = true;
            personUppgifterLabel.Location = new Point(109, 95);
            personUppgifterLabel.Name = "personUppgifterLabel";
            personUppgifterLabel.Size = new Size(0, 30);
            personUppgifterLabel.TabIndex = 0;
            // 
            // inloggadStatusStrip
            // 
            inloggadStatusStrip.ImageScalingSize = new Size(20, 20);
            inloggadStatusStrip.Items.AddRange(new ToolStripItem[] { inloggadTextLabel, inloggadMeddelandeLabel });
            inloggadStatusStrip.Location = new Point(0, 439);
            inloggadStatusStrip.Name = "inloggadStatusStrip";
            inloggadStatusStrip.Size = new Size(684, 22);
            inloggadStatusStrip.TabIndex = 7;
            inloggadStatusStrip.Text = "statusStrip";
            // 
            // inloggadTextLabel
            // 
            inloggadTextLabel.Name = "inloggadTextLabel";
            inloggadTextLabel.Size = new Size(83, 17);
            inloggadTextLabel.Text = "Inloggad som:";
            // 
            // inloggadMeddelandeLabel
            // 
            inloggadMeddelandeLabel.Name = "inloggadMeddelandeLabel";
            inloggadMeddelandeLabel.Size = new Size(0, 17);
            // 
            // personUppgifterKundForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(inloggadStatusStrip);
            Controls.Add(personUppgifterLabel);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "personUppgifterKundForm";
            Text = "Dina personuppgifter";
            inloggadStatusStrip.ResumeLayout(false);
            inloggadStatusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label personUppgifterLabel;
        private StatusStrip inloggadStatusStrip;
        private ToolStripStatusLabel inloggadTextLabel;
        private ToolStripStatusLabel inloggadMeddelandeLabel;
    }
}