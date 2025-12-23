namespace bankingapp
{
    partial class Menu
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
            menuStrip1 = new MenuStrip();
            newAccountToolStripMenuItem = new ToolStripMenuItem();
            newAccountToolStripMenuItem1 = new ToolStripMenuItem();
            updateToolStripMenuItem = new ToolStripMenuItem();
            allCustomersToolStripMenuItem = new ToolStripMenuItem();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            depositToolStripMenuItem = new ToolStripMenuItem();
            widthdrawToolStripMenuItem = new ToolStripMenuItem();
            transferToolStripMenuItem = new ToolStripMenuItem();
            fDFormToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            balanceSheetToolStripMenuItem = new ToolStripMenuItem();
            othersToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            changePasswordToolStripMenuItem = new ToolStripMenuItem();
            viewFDToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { newAccountToolStripMenuItem, transactionsToolStripMenuItem, viewToolStripMenuItem, othersToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // newAccountToolStripMenuItem
            // 
            newAccountToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newAccountToolStripMenuItem1, updateToolStripMenuItem, allCustomersToolStripMenuItem });
            newAccountToolStripMenuItem.Name = "newAccountToolStripMenuItem";
            newAccountToolStripMenuItem.Size = new Size(77, 24);
            newAccountToolStripMenuItem.Text = "Account";
            // 
            // newAccountToolStripMenuItem1
            // 
            newAccountToolStripMenuItem1.Name = "newAccountToolStripMenuItem1";
            newAccountToolStripMenuItem1.Size = new Size(249, 26);
            newAccountToolStripMenuItem1.Text = "New Account";
            newAccountToolStripMenuItem1.Click += newAccountToolStripMenuItem1_Click;
            // 
            // updateToolStripMenuItem
            // 
            updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            updateToolStripMenuItem.Size = new Size(249, 26);
            updateToolStripMenuItem.Text = "Update/Search Account";
            updateToolStripMenuItem.Click += updateToolStripMenuItem_Click;
            // 
            // allCustomersToolStripMenuItem
            // 
            allCustomersToolStripMenuItem.Name = "allCustomersToolStripMenuItem";
            allCustomersToolStripMenuItem.Size = new Size(249, 26);
            allCustomersToolStripMenuItem.Text = "All Customers";
            allCustomersToolStripMenuItem.Click += allCustomersToolStripMenuItem_Click;
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { depositToolStripMenuItem, widthdrawToolStripMenuItem, transferToolStripMenuItem, fDFormToolStripMenuItem });
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Size = new Size(104, 24);
            transactionsToolStripMenuItem.Text = "Transactions";
            // 
            // depositToolStripMenuItem
            // 
            depositToolStripMenuItem.Name = "depositToolStripMenuItem";
            depositToolStripMenuItem.Size = new Size(224, 26);
            depositToolStripMenuItem.Text = "Deposit";
            depositToolStripMenuItem.Click += depositToolStripMenuItem_Click;
            // 
            // widthdrawToolStripMenuItem
            // 
            widthdrawToolStripMenuItem.Name = "widthdrawToolStripMenuItem";
            widthdrawToolStripMenuItem.Size = new Size(224, 26);
            widthdrawToolStripMenuItem.Text = "widthdraw";
            widthdrawToolStripMenuItem.Click += widthdrawToolStripMenuItem_Click;
            // 
            // transferToolStripMenuItem
            // 
            transferToolStripMenuItem.Name = "transferToolStripMenuItem";
            transferToolStripMenuItem.Size = new Size(224, 26);
            transferToolStripMenuItem.Text = "Transfer";
            transferToolStripMenuItem.Click += transferToolStripMenuItem_Click;
            // 
            // fDFormToolStripMenuItem
            // 
            fDFormToolStripMenuItem.Name = "fDFormToolStripMenuItem";
            fDFormToolStripMenuItem.Size = new Size(224, 26);
            fDFormToolStripMenuItem.Text = "FD Form";
            fDFormToolStripMenuItem.Click += fDFormToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { balanceSheetToolStripMenuItem, viewFDToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(55, 24);
            viewToolStripMenuItem.Text = "View";
            // 
            // balanceSheetToolStripMenuItem
            // 
            balanceSheetToolStripMenuItem.Name = "balanceSheetToolStripMenuItem";
            balanceSheetToolStripMenuItem.Size = new Size(224, 26);
            balanceSheetToolStripMenuItem.Text = "Balance Sheet";
            balanceSheetToolStripMenuItem.Click += balanceSheetToolStripMenuItem_Click;
            // 
            // othersToolStripMenuItem
            // 
            othersToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logoutToolStripMenuItem, changePasswordToolStripMenuItem, exitToolStripMenuItem });
            othersToolStripMenuItem.Name = "othersToolStripMenuItem";
            othersToolStripMenuItem.Size = new Size(66, 24);
            othersToolStripMenuItem.Text = "Others";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(224, 26);
            logoutToolStripMenuItem.Text = "Logout";
            logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
            // 
            // changePasswordToolStripMenuItem
            // 
            changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            changePasswordToolStripMenuItem.Size = new Size(224, 26);
            changePasswordToolStripMenuItem.Text = "Change password";
            changePasswordToolStripMenuItem.Click += changePasswordToolStripMenuItem_Click;
            // 
            // viewFDToolStripMenuItem
            // 
            viewFDToolStripMenuItem.Name = "viewFDToolStripMenuItem";
            viewFDToolStripMenuItem.Size = new Size(224, 26);
            viewFDToolStripMenuItem.Text = "View FD";
            viewFDToolStripMenuItem.Click += viewFDToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(224, 26);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Menu";
            Text = "Menu";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem newAccountToolStripMenuItem;
        private ToolStripMenuItem newAccountToolStripMenuItem1;
        private ToolStripMenuItem updateToolStripMenuItem;
        private ToolStripMenuItem allCustomersToolStripMenuItem;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private ToolStripMenuItem depositToolStripMenuItem;
        private ToolStripMenuItem widthdrawToolStripMenuItem;
        private ToolStripMenuItem transferToolStripMenuItem;
        private ToolStripMenuItem fDFormToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem balanceSheetToolStripMenuItem;
        private ToolStripMenuItem viewFDToolStripMenuItem;
        private ToolStripMenuItem othersToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
    }
}