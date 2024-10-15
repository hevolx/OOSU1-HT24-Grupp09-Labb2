namespace WinFormGUI
{
    partial class LoggaIn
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
            txtMejladress = new TextBox();
            txtLösenord = new TextBox();
            btnLoggaIn = new Button();
            SuspendLayout();
            // 
            // txtMejladress
            // 
            txtMejladress.Location = new Point(320, 151);
            txtMejladress.Name = "txtMejladress";
            txtMejladress.Size = new Size(200, 27);
            txtMejladress.TabIndex = 0;
            txtMejladress.Text = "mejl";
            // 
            // txtLösenord
            // 
            txtLösenord.Location = new Point(320, 205);
            txtLösenord.Name = "txtLösenord";
            txtLösenord.Size = new Size(200, 27);
            txtLösenord.TabIndex = 1;
            txtLösenord.Text = "lösen";
            // 
            // btnLoggaIn
            // 
            btnLoggaIn.Location = new Point(666, 392);
            btnLoggaIn.Name = "btnLoggaIn";
            btnLoggaIn.Size = new Size(94, 29);
            btnLoggaIn.TabIndex = 2;
            btnLoggaIn.Text = "button1";
            btnLoggaIn.UseVisualStyleBackColor = true;
            btnLoggaIn.Click += btnLoggaIn_Click;
            // 
            // LoggaIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoggaIn);
            Controls.Add(txtLösenord);
            Controls.Add(txtMejladress);
            Name = "LoggaIn";
            Text = "LoggaIn";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMejladress;
        private TextBox txtLösenord;
        private Button btnLoggaIn;
    }
}