namespace bankingapp
{
    partial class FDForm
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
            principal = new TextBox();
            mode = new ComboBox();
            update = new Button();
            rate = new TextBox();
            acctext = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            dayss = new TextBox();
            datetxt = new Label();
            SuspendLayout();
            // 
            // principal
            // 
            principal.Location = new Point(177, 176);
            principal.Name = "principal";
            principal.Size = new Size(260, 27);
            principal.TabIndex = 59;
            // 
            // mode
            // 
            mode.FormattingEnabled = true;
            mode.Items.AddRange(new object[] { "Cash", "Cheque" });
            mode.Location = new Point(177, 131);
            mode.Name = "mode";
            mode.Size = new Size(260, 28);
            mode.TabIndex = 57;
            // 
            // update
            // 
            update.Location = new Point(369, 339);
            update.Name = "update";
            update.Size = new Size(94, 29);
            update.TabIndex = 56;
            update.Text = "update";
            update.UseVisualStyleBackColor = true;
            update.Click += update_Click;
            // 
            // rate
            // 
            rate.Location = new Point(177, 221);
            rate.Name = "rate";
            rate.Size = new Size(260, 27);
            rate.TabIndex = 55;
            // 
            // acctext
            // 
            acctext.Location = new Point(177, 89);
            acctext.Name = "acctext";
            acctext.Size = new Size(260, 27);
            acctext.TabIndex = 54;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(60, 266);
            label9.Name = "label9";
            label9.Size = new Size(85, 20);
            label9.TabIndex = 53;
            label9.Text = "Period(day)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(60, 134);
            label8.Name = "label8";
            label8.Size = new Size(48, 20);
            label8.TabIndex = 52;
            label8.Text = "Mode";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(60, 176);
            label7.Name = "label7";
            label7.Size = new Size(57, 20);
            label7.TabIndex = 51;
            label7.Text = "Rupees";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 86);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 49;
            label2.Text = "Account No.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(369, 29);
            label1.Name = "label1";
            label1.Size = new Size(118, 20);
            label1.TabIndex = 48;
            label1.Text = "Deposit Amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 224);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 50;
            label3.Text = "Interest(%)";
            // 
            // dayss
            // 
            dayss.Location = new Point(177, 266);
            dayss.Name = "dayss";
            dayss.Size = new Size(260, 27);
            dayss.TabIndex = 60;
            // 
            // datetxt
            // 
            datetxt.AutoSize = true;
            datetxt.Location = new Point(178, 54);
            datetxt.Name = "datetxt";
            datetxt.Size = new Size(45, 20);
            datetxt.TabIndex = 61;
            datetxt.Text = "dates";
            // 
            // FDForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(datetxt);
            Controls.Add(dayss);
            Controls.Add(principal);
            Controls.Add(mode);
            Controls.Add(update);
            Controls.Add(rate);
            Controls.Add(acctext);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FDForm";
            Text = "FDForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox principal;
        private ComboBox mode;
        private Button update;
        private TextBox rate;
        private TextBox acctext;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox dayss;
        private Label datetxt;
    }
}