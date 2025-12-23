namespace bankingapp
{
    partial class Diposite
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
            label1 = new Label();
            amounts = new NumericUpDown();
            mode = new ComboBox();
            update = new Button();
            nametxt = new TextBox();
            acctext = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label3 = new Label();
            label2 = new Label();
            oldbalance = new TextBox();
            detail = new Button();
            datecu = new Label();
            ((System.ComponentModel.ISupportInitialize)amounts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 39);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 0;
            label1.Text = "Date";
            // 
            // amounts
            // 
            amounts.Location = new Point(155, 260);
            amounts.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            amounts.Name = "amounts";
            amounts.Size = new Size(150, 27);
            amounts.TabIndex = 46;
            // 
            // mode
            // 
            mode.FormattingEnabled = true;
            mode.Items.AddRange(new object[] { "Cash", "Cheque" });
            mode.Location = new Point(155, 215);
            mode.Name = "mode";
            mode.Size = new Size(260, 28);
            mode.TabIndex = 45;
            // 
            // update
            // 
            update.Location = new Point(347, 333);
            update.Name = "update";
            update.Size = new Size(94, 29);
            update.TabIndex = 41;
            update.Text = "update";
            update.UseVisualStyleBackColor = true;
            update.Click += save_Click;
            // 
            // nametxt
            // 
            nametxt.Location = new Point(155, 125);
            nametxt.Name = "nametxt";
            nametxt.Size = new Size(260, 27);
            nametxt.TabIndex = 39;
            // 
            // acctext
            // 
            acctext.Location = new Point(155, 83);
            acctext.Name = "acctext";
            acctext.Size = new Size(260, 27);
            acctext.TabIndex = 38;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(38, 260);
            label9.Name = "label9";
            label9.Size = new Size(118, 20);
            label9.TabIndex = 33;
            label9.Text = "Deposit Amount";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(38, 215);
            label8.Name = "label8";
            label8.Size = new Size(48, 20);
            label8.TabIndex = 32;
            label8.Text = "Mode";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(38, 170);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 31;
            label7.Text = "Old Balance";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 125);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 27;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 80);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 26;
            label2.Text = "Account No.";
            // 
            // oldbalance
            // 
            oldbalance.Location = new Point(155, 170);
            oldbalance.Name = "oldbalance";
            oldbalance.Size = new Size(260, 27);
            oldbalance.TabIndex = 47;
            // 
            // detail
            // 
            detail.Location = new Point(591, 51);
            detail.Name = "detail";
            detail.Size = new Size(94, 29);
            detail.TabIndex = 48;
            detail.Text = "Get Details";
            detail.UseVisualStyleBackColor = true;
            detail.Click += detail_Click;
            // 
            // datecu
            // 
            datecu.AutoSize = true;
            datecu.Location = new Point(155, 39);
            datecu.Name = "datecu";
            datecu.Size = new Size(41, 20);
            datecu.TabIndex = 49;
            datecu.Text = "Date";
            // 
            // Diposite
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(datecu);
            Controls.Add(detail);
            Controls.Add(oldbalance);
            Controls.Add(amounts);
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
            Name = "Diposite";
            Text = "Credit Fom";
            ((System.ComponentModel.ISupportInitialize)amounts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown amounts;
        private ComboBox mode;
        private Button update;
        private TextBox nametxt;
        private TextBox acctext;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label3;
        private Label label2;
        private TextBox oldbalance;
        private Button detail;
        private Label datecu;
    }
}