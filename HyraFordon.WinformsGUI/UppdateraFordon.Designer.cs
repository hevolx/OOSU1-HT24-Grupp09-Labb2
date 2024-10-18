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
            textBoxBatteriNivå = new TextBox();
            comboBoxTyp = new ComboBox();
            comboBoxStatus = new ComboBox();
            comboBoxStation = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSparaÄndring = new Button();
            SuspendLayout();
            // 
            // textBoxBatteriNivå
            // 
            textBoxBatteriNivå.Location = new Point(153, 117);
            textBoxBatteriNivå.Name = "textBoxBatteriNivå";
            textBoxBatteriNivå.Size = new Size(151, 27);
            textBoxBatteriNivå.TabIndex = 0;
            // 
            // comboBoxTyp
            // 
            comboBoxTyp.FormattingEnabled = true;
            comboBoxTyp.Location = new Point(153, 56);
            comboBoxTyp.Name = "comboBoxTyp";
            comboBoxTyp.Size = new Size(151, 28);
            comboBoxTyp.TabIndex = 1;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(155, 189);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(151, 28);
            comboBoxStatus.TabIndex = 2;
            // 
            // comboBoxStation
            // 
            comboBoxStation.FormattingEnabled = true;
            comboBoxStation.Location = new Point(154, 257);
            comboBoxStation.Name = "comboBoxStation";
            comboBoxStation.Size = new Size(151, 28);
            comboBoxStation.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 59);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 4;
            label1.Text = "Ändra typ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 124);
            label2.Name = "label2";
            label2.Size = new Size(127, 20);
            label2.TabIndex = 5;
            label2.Text = "Ändra batterinivå:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(62, 192);
            label3.Name = "label3";
            label3.Size = new Size(94, 20);
            label3.TabIndex = 6;
            label3.Text = "Ändra status:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(62, 260);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 7;
            label4.Text = "Ändra station";
            // 
            // btnSparaÄndring
            // 
            btnSparaÄndring.Location = new Point(150, 346);
            btnSparaÄndring.Name = "btnSparaÄndring";
            btnSparaÄndring.Size = new Size(154, 29);
            btnSparaÄndring.TabIndex = 8;
            btnSparaÄndring.Text = "Spara ändring";
            btnSparaÄndring.UseVisualStyleBackColor = true;
            btnSparaÄndring.Click += btnSparaÄndring_Click;
            // 
            // UppdateraFordon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSparaÄndring);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBoxStation);
            Controls.Add(comboBoxStatus);
            Controls.Add(comboBoxTyp);
            Controls.Add(textBoxBatteriNivå);
            Name = "UppdateraFordon";
            Text = "UppdateraFordon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxBatteriNivå;
        private ComboBox comboBoxTyp;
        private ComboBox comboBoxStatus;
        private ComboBox comboBoxStation;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnSparaÄndring;
    }
}