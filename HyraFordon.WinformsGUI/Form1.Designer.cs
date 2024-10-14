namespace HyraFordon.WinformsGUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            förNamn = new TextBox();
            label1 = new Label();
            label2 = new Label();
            efterNamn = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(285, 340);
            button1.Name = "button1";
            button1.Size = new Size(208, 82);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // förNamn
            // 
            förNamn.Location = new Point(271, 149);
            förNamn.Name = "förNamn";
            förNamn.Size = new Size(242, 31);
            förNamn.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(182, 155);
            label1.Name = "label1";
            label1.Size = new Size(83, 25);
            label1.TabIndex = 2;
            label1.Text = "Förnamn";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(172, 227);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 4;
            label2.Text = "Efternamn";
            // 
            // efterNamn
            // 
            efterNamn.Location = new Point(271, 224);
            efterNamn.Name = "efterNamn";
            efterNamn.Size = new Size(242, 31);
            efterNamn.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(efterNamn);
            Controls.Add(label1);
            Controls.Add(förNamn);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox förNamn;
        private Label label1;
        private Label label2;
        private TextBox efterNamn;
    }
}
