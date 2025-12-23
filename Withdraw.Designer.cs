namespace bankingapp
{
    partial class Withdraw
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
            detail = new Button();
            oldbalance = new TextBox();
            withdrawam = new NumericUpDown();
            mode = new ComboBox();
            update = new Button();
            nametxt = new TextBox();
            acctext = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            datecu = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)withdrawam).BeginInit();
            SuspendLayout();
            // 
            // detail
            // 
            detail.Location = new Point(591, 48);
            detail.Name = "detail";
            detail.Size = new Size(94, 29);
            detail.TabIndex = 61;
            detail.Text = "Get Details";
            detail.UseVisualStyleBackColor = true;
            // 
            // oldbalance
            // 
            oldbalance.Location = new Point(155, 167);
            oldbalance.Name = "oldbalance";
            oldbalance.Size = new Size(260, 27);
            oldbalance.TabIndex = 60;
            // 
            // withdrawam
            // 
            withdrawam.Location = new Point(155, 257);
            withdrawam.Name = "withdrawam";
            withdrawam.Size = new Size(150, 27);
            withdrawam.TabIndex = 59;
            // 
            // mode
            // 
            mode.FormattingEnabled = true;
            mode.Items.AddRange(new object[] { "Cash", "Cheque" });
            mode.Location = new Point(155, 212);
            mode.Name = "mode";
            mode.Size = new Size(260, 28);
            mode.TabIndex = 58;
            // 
            // update
            // 
            update.Location = new Point(347, 330);
            update.Name = "update";
            update.Size = new Size(94, 29);
            update.TabIndex = 57;
            update.Text = "save";
            update.UseVisualStyleBackColor = true;
            // 
            // nametxt
            // 
            nametxt.Location = new Point(155, 122);
            nametxt.Name = "nametxt";
            nametxt.Size = new Size(260, 27);
            nametxt.TabIndex = 56;
            // 
            // acctext
            // 
            acctext.Location = new Point(155, 80);
            acctext.Name = "acctext";
            acctext.Size = new Size(260, 27);
            acctext.TabIndex = 55;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(38, 257);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 54;
            label9.Text = "Amount";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(38, 212);
            label8.Name = "label8";
            label8.Size = new Size(48, 20);
            label8.TabIndex = 53;
            label8.Text = "Mode";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(38, 167);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 52;
            label7.Text = "Old Balance";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 122);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 51;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 77);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 50;
            label2.Text = "Account No.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(347, 20);
            label1.Name = "label1";
            label1.Size = new Size(118, 20);
            label1.TabIndex = 49;
            label1.Text = "Deposit Amount";
            // 
            // datecu
            // 
            datecu.AutoSize = true;
            datecu.Location = new Point(155, 304);
            datecu.Name = "datecu";
            datecu.Size = new Size(41, 20);
            datecu.TabIndex = 63;
            datecu.Text = "Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 304);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 62;
            label4.Text = "Date";
            // 
            // Withdraw
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(datecu);
            Controls.Add(label4);
            Controls.Add(detail);
            Controls.Add(oldbalance);
            Controls.Add(withdrawam);
            Controls.Add(mode);
            Controls.Add(update);
            Controls.Add(nametxt);
            Controls.Add(acctext);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Withdraw";
            Text = "Withdraw";
            ((System.ComponentModel.ISupportInitialize)withdrawam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button detail;
        private TextBox oldbalance;
        private NumericUpDown withdrawam;
        private ComboBox mode;
        private Button update;
        private TextBox nametxt;
        private TextBox acctext;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label datecu;
        private Label label4;
    }
}