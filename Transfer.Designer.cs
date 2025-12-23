namespace bankingapp
{
    partial class Transfer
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
            currentbalance = new TextBox();
            balance = new NumericUpDown();
            update = new Button();
            nametxt = new TextBox();
            acctext = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label3 = new Label();
            label2 = new Label();
            datetxt = new Label();
            Daccount = new TextBox();
            ((System.ComponentModel.ISupportInitialize)balance).BeginInit();
            SuspendLayout();
            // 
            // detail
            // 
            detail.Location = new Point(589, 40);
            detail.Name = "detail";
            detail.Size = new Size(94, 29);
            detail.TabIndex = 61;
            detail.Text = "Show Details";
            detail.UseVisualStyleBackColor = true;
            detail.Click += detail_Click;
            // 
            // currentbalance
            // 
            currentbalance.Location = new Point(185, 159);
            currentbalance.Name = "currentbalance";
            currentbalance.Size = new Size(240, 27);
            currentbalance.TabIndex = 60;
            // 
            // balance
            // 
            balance.Location = new Point(153, 249);
            balance.Name = "balance";
            balance.Size = new Size(150, 27);
            balance.TabIndex = 59;
            // 
            // update
            // 
            update.Location = new Point(345, 322);
            update.Name = "update";
            update.Size = new Size(94, 29);
            update.TabIndex = 57;
            update.Text = "update";
            update.UseVisualStyleBackColor = true;
            update.Click += update_Click;
            // 
            // nametxt
            // 
            nametxt.Location = new Point(185, 114);
            nametxt.Name = "nametxt";
            nametxt.Size = new Size(231, 27);
            nametxt.TabIndex = 56;
            // 
            // acctext
            // 
            acctext.Location = new Point(185, 69);
            acctext.Name = "acctext";
            acctext.Size = new Size(240, 27);
            acctext.TabIndex = 55;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(36, 249);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 54;
            label9.Text = "Amount";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(36, 204);
            label8.Name = "label8";
            label8.Size = new Size(143, 20);
            label8.TabIndex = 53;
            label8.Text = "Destination Account";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 159);
            label7.Name = "label7";
            label7.Size = new Size(113, 20);
            label7.TabIndex = 52;
            label7.Text = "Current Balance";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 114);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 51;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 69);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 50;
            label2.Text = "Account No.";
            // 
            // datetxt
            // 
            datetxt.AutoSize = true;
            datetxt.Location = new Point(185, 27);
            datetxt.Name = "datetxt";
            datetxt.Size = new Size(39, 20);
            datetxt.TabIndex = 49;
            datetxt.Text = "date";
            // 
            // Daccount
            // 
            Daccount.Location = new Point(185, 204);
            Daccount.Name = "Daccount";
            Daccount.Size = new Size(240, 27);
            Daccount.TabIndex = 62;
            // 
            // Transfer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Daccount);
            Controls.Add(detail);
            Controls.Add(currentbalance);
            Controls.Add(balance);
            Controls.Add(update);
            Controls.Add(nametxt);
            Controls.Add(acctext);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(datetxt);
            Name = "Transfer";
            Text = "Transfer";
            ((System.ComponentModel.ISupportInitialize)balance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button detail;
        private TextBox currentbalance;
        private NumericUpDown balance;
        private Button update;
        private TextBox nametxt;
        private TextBox acctext;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label3;
        private Label label2;
        private Label datetxt;
        private TextBox Daccount;
    }
}