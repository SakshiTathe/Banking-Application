namespace bankingapp
{
    partial class GetAllCustomer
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            Account = new DataGridViewTextBoxColumn();
            names = new DataGridViewTextBoxColumn();
            dob = new DataGridViewTextBoxColumn();
            phone = new DataGridViewTextBoxColumn();
            address = new DataGridViewTextBoxColumn();
            balance = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Account, names, dob, phone, address, balance });
            dataGridView1.Location = new Point(12, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(858, 389);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(390, 9);
            label1.Name = "label1";
            label1.Size = new Size(143, 28);
            label1.TabIndex = 1;
            label1.Text = "All Customers";
            // 
            // Account
            // 
            Account.DataPropertyName = "Account_No";
            Account.HeaderText = "Account No.";
            Account.MinimumWidth = 6;
            Account.Name = "Account";
            Account.ReadOnly = true;
            Account.Width = 125;
            // 
            // names
            // 
            names.DataPropertyName = "Name";
            names.HeaderText = "Name";
            names.MinimumWidth = 7;
            names.Name = "names";
            names.Width = 125;
            // 
            // dob
            // 
            dob.DataPropertyName = "DOB";
            dob.HeaderText = "Date Of Birth";
            dob.MinimumWidth = 6;
            dob.Name = "dob";
            dob.Width = 125;
            // 
            // phone
            // 
            phone.DataPropertyName = "PhoneNo";
            phone.HeaderText = "Phone No.";
            phone.MinimumWidth = 6;
            phone.Name = "phone";
            phone.Width = 125;
            // 
            // address
            // 
            address.DataPropertyName = "Address";
            address.HeaderText = "Address";
            address.MinimumWidth = 7;
            address.Name = "address";
            address.Width = 125;
            // 
            // balance
            // 
            balance.DataPropertyName = "Balance";
            balance.HeaderText = "Balance";
            balance.MinimumWidth = 6;
            balance.Name = "balance";
            balance.Width = 125;
            // 
            // GetAllCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 450);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "GetAllCustomer";
            Text = "GetAllCustomer";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private DataGridViewTextBoxColumn Account;
        private DataGridViewTextBoxColumn names;
        private DataGridViewTextBoxColumn dob;
        private DataGridViewTextBoxColumn phone;
        private DataGridViewTextBoxColumn address;
        private DataGridViewTextBoxColumn balance;
    }
}