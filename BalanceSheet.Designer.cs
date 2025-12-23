namespace bankingapp
{
    partial class BalanceSheet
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
            textBox1 = new TextBox();
            shows = new Button();
            debit = new DataGridView();
            deposite = new DataGridView();
            transfer = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)debit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)deposite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)transfer).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(95, 13);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(223, 27);
            textBox1.TabIndex = 0;
            // 
            // shows
            // 
            shows.Location = new Point(408, 18);
            shows.Name = "shows";
            shows.Size = new Size(94, 29);
            shows.TabIndex = 1;
            shows.Text = "Show";
            shows.UseVisualStyleBackColor = true;
            // 
            // debit
            // 
            debit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            debit.Location = new Point(12, 57);
            debit.Name = "debit";
            debit.RowHeadersWidth = 51;
            debit.Size = new Size(330, 381);
            debit.TabIndex = 2;
            // 
            // deposite
            // 
            deposite.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            deposite.Location = new Point(368, 57);
            deposite.Name = "deposite";
            deposite.RowHeadersWidth = 51;
            deposite.Size = new Size(330, 381);
            deposite.TabIndex = 3;
            // 
            // transfer
            // 
            transfer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            transfer.Location = new Point(737, 57);
            transfer.Name = "transfer";
            transfer.RowHeadersWidth = 51;
            transfer.Size = new Size(330, 381);
            transfer.TabIndex = 4;
             // 
            // BalanceSheet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1079, 450);
            Controls.Add(transfer);
            Controls.Add(deposite);
            Controls.Add(debit);
            Controls.Add(shows);
            Controls.Add(textBox1);
            Name = "BalanceSheet";
            Text = "BalanceSheet";
            ((System.ComponentModel.ISupportInitialize)debit).EndInit();
            ((System.ComponentModel.ISupportInitialize)deposite).EndInit();
            ((System.ComponentModel.ISupportInitialize)transfer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button shows;
        private DataGridView debit;
        private DataGridView deposite;
        private DataGridView transfer;
    }
}