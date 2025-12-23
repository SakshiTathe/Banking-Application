namespace bankingapp
{
    partial class ChangePassword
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
            oldpass = new TextBox();
            uname = new TextBox();
            label3 = new Label();
            label2 = new Label();
            retype = new TextBox();
            newpass = new TextBox();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            passchange = new Button();
            SuspendLayout();
            // 
            // oldpass
            // 
            oldpass.Location = new Point(187, 126);
            oldpass.Name = "oldpass";
            oldpass.Size = new Size(260, 27);
            oldpass.TabIndex = 21;
            // 
            // uname
            // 
            uname.Location = new Point(187, 79);
            uname.Name = "uname";
            uname.Size = new Size(260, 27);
            uname.TabIndex = 20;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 126);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 19;
            label3.Text = "Old Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 81);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 18;
            label2.Text = "UserName";
            // 
            // retype
            // 
            retype.Location = new Point(187, 229);
            retype.Name = "retype";
            retype.Size = new Size(260, 27);
            retype.TabIndex = 25;
            // 
            // newpass
            // 
            newpass.Location = new Point(187, 182);
            newpass.Name = "newpass";
            newpass.Size = new Size(260, 27);
            newpass.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 229);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 23;
            label1.Text = "Retype Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 184);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 22;
            label4.Text = "New Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(345, 29);
            label5.Name = "label5";
            label5.Size = new Size(124, 20);
            label5.TabIndex = 26;
            label5.Text = "Change Password";
            // 
            // passchange
            // 
            passchange.Location = new Point(269, 305);
            passchange.Name = "passchange";
            passchange.Size = new Size(94, 29);
            passchange.TabIndex = 27;
            passchange.Text = "Change";
            passchange.UseVisualStyleBackColor = true;
            passchange.Click += passchange_Click;
            // 
            // ChangePassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(passchange);
            Controls.Add(label5);
            Controls.Add(retype);
            Controls.Add(newpass);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(oldpass);
            Controls.Add(uname);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "ChangePassword";
            Text = "ChangePassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox oldpass;
        private TextBox uname;
        private Label label3;
        private Label label2;
        private TextBox retype;
        private TextBox newpass;
        private Label label1;
        private Label label4;
        private Label label5;
        private Button passchange;
    }
}