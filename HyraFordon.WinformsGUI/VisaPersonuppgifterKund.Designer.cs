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
            // personUppgifterKundForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(personUppgifterLabel);
            Font = new Font("Segoe UI", 16F);
            Margin = new Padding(5, 6, 5, 6);
            Name = "personUppgifterKundForm";
            Text = "Dina personuppgifter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label personUppgifterLabel;
    }
}