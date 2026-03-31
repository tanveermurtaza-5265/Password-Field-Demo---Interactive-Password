namespace Password_Field_Demo___Interactive_Password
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
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            txtPassword = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblStatus = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(156, 34);
            label1.Name = "label1";
            label1.Size = new Size(386, 41);
            label1.TabIndex = 0;
            label1.Text = "Interactive Password Field";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 290);
            label2.Name = "label2";
            label2.Size = new Size(205, 28);
            label2.TabIndex = 2;
            label2.Text = "Interactive Features:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(txtPassword);
            panel1.Location = new Point(36, 101);
            panel1.Name = "panel1";
            panel1.Size = new Size(615, 160);
            panel1.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(28, 23);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(556, 34);
            txtPassword.TabIndex = 0;
            txtPassword.Click += txtPassword_Click;
            txtPassword.TextChanged += txtPassword_TextChanged;
            txtPassword.MouseDoubleClick += txtPassword_MouseDoubleClick;
            txtPassword.MouseDown += txtPassword_MouseDown;
            txtPassword.MouseEnter += txtPassword_MouseEnter;
            txtPassword.MouseLeave += txtPassword_MouseLeave;
            txtPassword.MouseHover += txtPassword_MouseHover;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(64, 318);
            label3.Name = "label3";
            label3.Size = new Size(215, 28);
            label3.TabIndex = 4;
            label3.Text = "Hover-Reveal Password";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(64, 346);
            label4.Name = "label4";
            label4.Size = new Size(367, 28);
            label4.TabIndex = 5;
            label4.Text = "Right-Click - Generate random password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(64, 374);
            label5.Name = "label5";
            label5.Size = new Size(267, 28);
            label5.TabIndex = 6;
            label5.Text = "Left-click - Copy to clipboard";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(64, 402);
            label6.Name = "label6";
            label6.Size = new Size(272, 28);
            label6.TabIndex = 7;
            label6.Text = "Double-click - Clear password";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(285, 452);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(146, 28);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status : Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(715, 502);
            Controls.Add(lblStatus);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Field Demo - Internative Password";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Panel panel1;
        private TextBox txtPassword;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblStatus;
    }
}
