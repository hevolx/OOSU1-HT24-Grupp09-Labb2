namespace HyraFordon.WinformsGUI
{
    partial class SkapaFordon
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
            textBoxBatteriNivå = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSkapaFordon = new Button();
            comboBoxTyp = new ComboBox();
            comboBoxStatus = new ComboBox();
            comboBoxStation = new ComboBox();
            SuspendLayout();
            // 
            // textBoxBatteriNivå
            // 
            textBoxBatteriNivå.Location = new Point(164, 166);
            textBoxBatteriNivå.Name = "textBoxBatteriNivå";
            textBoxBatteriNivå.PlaceholderText = "Ange batterinivå (0-100)";
            textBoxBatteriNivå.Size = new Size(182, 27);
            textBoxBatteriNivå.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 102);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 4;
            label1.Text = "Välj typ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 173);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 5;
            label2.Text = "Batterinivå";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 236);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 6;
            label3.Text = "Välj status:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 301);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 7;
            label4.Text = "Välj Station:";
            // 
            // btnSkapaFordon
            // 
            btnSkapaFordon.Location = new Point(203, 364);
            btnSkapaFordon.Name = "btnSkapaFordon";
            btnSkapaFordon.Size = new Size(94, 29);
            btnSkapaFordon.TabIndex = 8;
            btnSkapaFordon.Text = "Lägg till Fordon";
            btnSkapaFordon.UseVisualStyleBackColor = true;
            btnSkapaFordon.Click += btnSkapaFordon_Click;
            // 
            // comboBoxTyp
            // 
            comboBoxTyp.FormattingEnabled = true;
            comboBoxTyp.Location = new Point(164, 102);
            comboBoxTyp.Name = "comboBoxTyp";
            comboBoxTyp.Size = new Size(182, 28);
            comboBoxTyp.TabIndex = 9;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(163, 242);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(183, 28);
            comboBoxStatus.TabIndex = 10;
            // 
            // comboBoxStation
            // 
            comboBoxStation.FormattingEnabled = true;
            comboBoxStation.Location = new Point(163, 298);
            comboBoxStation.Name = "comboBoxStation";
            comboBoxStation.Size = new Size(183, 28);
            comboBoxStation.TabIndex = 11;
            // 
            // SkapaFordon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBoxStation);
            Controls.Add(comboBoxStatus);
            Controls.Add(comboBoxTyp);
            Controls.Add(btnSkapaFordon);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxBatteriNivå);
            Name = "SkapaFordon";
            Text = "SkapaFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBoxBatteriNivå;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnSkapaFordon;
        private ComboBox comboBoxTyp;
        private ComboBox comboBoxStatus;
        private ComboBox comboBoxStation;
    }
}