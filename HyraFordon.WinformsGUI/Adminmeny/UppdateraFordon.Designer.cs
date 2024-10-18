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
            textBoxBatterinivå = new TextBox();
            statusComboBox = new ComboBox();
            typComboBox = new ComboBox();
            stationComboBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSparaÄndringar = new Button();
            SuspendLayout();
            // 
            // textBoxBatterinivå
            // 
            textBoxBatterinivå.Location = new Point(138, 140);
            textBoxBatterinivå.Name = "textBoxBatterinivå";
            textBoxBatterinivå.Size = new Size(125, 27);
            textBoxBatterinivå.TabIndex = 2;
            // 
            // comboBoxStatus
            // 
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Location = new Point(138, 205);
            statusComboBox.Name = "comboBoxStatus";
            statusComboBox.Size = new Size(151, 28);
            statusComboBox.TabIndex = 3;
            // 
            // comboBoxTyp
            // 
            typComboBox.FormattingEnabled = true;
            typComboBox.Location = new Point(138, 68);
            typComboBox.Name = "comboBoxTyp";
            typComboBox.Size = new Size(151, 28);
            typComboBox.TabIndex = 4;
            // 
            // comboBoxStation
            // 
            stationComboBox.FormattingEnabled = true;
            stationComboBox.Location = new Point(138, 288);
            stationComboBox.Name = "comboBoxStation";
            stationComboBox.Size = new Size(151, 28);
            stationComboBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 76);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 6;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 143);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 7;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 215);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 8;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 291);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 9;
            label4.Text = "label4";
            // 
            // btnSparaÄndringar
            // 
            btnSparaÄndringar.Location = new Point(396, 309);
            btnSparaÄndringar.Name = "btnSparaÄndringar";
            btnSparaÄndringar.Size = new Size(170, 29);
            btnSparaÄndringar.TabIndex = 10;
            btnSparaÄndringar.Text = "Spara ändringar";
            btnSparaÄndringar.UseVisualStyleBackColor = true;
            btnSparaÄndringar.Click += btnSparaÄndringar_Click;
            // 
            // UppdateraFordon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSparaÄndringar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(stationComboBox);
            Controls.Add(typComboBox);
            Controls.Add(statusComboBox);
            Controls.Add(textBoxBatterinivå);
            Name = "UppdateraFordon";
            Text = "UppdateraFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxBatterinivå;
        private ComboBox statusComboBox;
        private ComboBox typComboBox;
        private ComboBox stationComboBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnSparaÄndringar;
    }
}