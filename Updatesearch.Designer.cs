namespace bankingapp
{
    partial class Updatesearch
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
            dist = new ComboBox();
            state = new ComboBox();
            phonetxt = new MaskedTextBox();
            updatebt = new Button();
            address = new TextBox();
            mother = new TextBox();
            nametxt = new TextBox();
            father = new TextBox();
            acctext = new TextBox();
            photoup = new Label();
            profile = new PictureBox();
            groupBox2 = new GroupBox();
            other = new RadioButton();
            female = new RadioButton();
            male = new RadioButton();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            groupBox1 = new GroupBox();
            unmarried = new RadioButton();
            married = new RadioButton();
            label11 = new Label();
            label10 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            delete = new Button();
            details = new Button();
            search = new Button();
            datedob = new TextBox();
            ((System.ComponentModel.ISupportInitialize)profile).BeginInit();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dist
            // 
            dist.FormattingEnabled = true;
            dist.Location = new Point(143, 350);
            dist.Name = "dist";
            dist.Size = new Size(260, 28);
            dist.TabIndex = 49;
            // 
            // state
            // 
            state.FormattingEnabled = true;
            state.Location = new Point(143, 305);
            state.Name = "state";
            state.Size = new Size(260, 28);
            state.TabIndex = 48;
            // 
            // phonetxt
            // 
            phonetxt.Location = new Point(143, 212);
            phonetxt.Mask = "0000000000";
            phonetxt.Name = "phonetxt";
            phonetxt.Size = new Size(260, 27);
            phonetxt.TabIndex = 47;
            // 
            // updatebt
            // 
            updatebt.Location = new Point(51, 432);
            updatebt.Name = "updatebt";
            updatebt.Size = new Size(94, 29);
            updatebt.TabIndex = 45;
            updatebt.Text = "Update";
            updatebt.UseVisualStyleBackColor = true;
            updatebt.Click += updatebt_Click;
            // 
            // address
            // 
            address.Location = new Point(143, 260);
            address.Name = "address";
            address.Size = new Size(260, 27);
            address.TabIndex = 44;
            // 
            // mother
            // 
            mother.Location = new Point(577, 350);
            mother.Name = "mother";
            mother.Size = new Size(260, 27);
            mother.TabIndex = 43;
            // 
            // nametxt
            // 
            nametxt.Location = new Point(143, 125);
            nametxt.Name = "nametxt";
            nametxt.Size = new Size(260, 27);
            nametxt.TabIndex = 42;
            // 
            // father
            // 
            father.Location = new Point(577, 396);
            father.Name = "father";
            father.Size = new Size(260, 27);
            father.TabIndex = 41;
            // 
            // acctext
            // 
            acctext.Location = new Point(143, 78);
            acctext.Name = "acctext";
            acctext.Size = new Size(260, 27);
            acctext.TabIndex = 40;
            // 
            // photoup
            // 
            photoup.AutoSize = true;
            photoup.Location = new Point(634, 152);
            photoup.Name = "photoup";
            photoup.Size = new Size(101, 20);
            photoup.TabIndex = 39;
            photoup.Text = "Upload Photo";
            photoup.Click += photoup_Click;
            // 
            // profile
            // 
            profile.Location = new Point(614, 17);
            profile.Name = "profile";
            profile.Size = new Size(139, 128);
            profile.TabIndex = 38;
            profile.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(other);
            groupBox2.Controls.Add(female);
            groupBox2.Controls.Add(male);
            groupBox2.Location = new Point(443, 170);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(316, 78);
            groupBox2.TabIndex = 37;
            groupBox2.TabStop = false;
            groupBox2.Text = "Gender";
            // 
            // other
            // 
            other.AutoSize = true;
            other.Location = new Point(225, 30);
            other.Name = "other";
            other.Size = new Size(67, 24);
            other.TabIndex = 2;
            other.TabStop = true;
            other.Text = "Other";
            other.UseVisualStyleBackColor = true;
            // 
            // female
            // 
            female.AutoSize = true;
            female.Location = new Point(111, 30);
            female.Name = "female";
            female.Size = new Size(78, 24);
            female.TabIndex = 1;
            female.TabStop = true;
            female.Text = "Female";
            female.UseVisualStyleBackColor = true;
            // 
            // male
            // 
            male.AutoSize = true;
            male.Location = new Point(6, 30);
            male.Name = "male";
            male.Size = new Size(63, 24);
            male.TabIndex = 0;
            male.TabStop = true;
            male.Text = "Male";
            male.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            listView1.BackColor = Color.IndianRed;
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(765, 54);
            listView1.Name = "listView1";
            listView1.Size = new Size(280, 271);
            listView1.TabIndex = 2;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Field";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Value";
            columnHeader2.Width = 130;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(unmarried);
            groupBox1.Controls.Add(married);
            groupBox1.Location = new Point(437, 263);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(316, 70);
            groupBox1.TabIndex = 36;
            groupBox1.TabStop = false;
            groupBox1.Text = "Maritial Status";
            // 
            // unmarried
            // 
            unmarried.AutoSize = true;
            unmarried.Location = new Point(119, 30);
            unmarried.Name = "unmarried";
            unmarried.Size = new Size(100, 24);
            unmarried.TabIndex = 1;
            unmarried.TabStop = true;
            unmarried.Text = "UnMarried";
            unmarried.UseVisualStyleBackColor = true;
            // 
            // married
            // 
            married.AutoSize = true;
            married.Location = new Point(6, 30);
            married.Name = "married";
            married.Size = new Size(82, 24);
            married.TabIndex = 0;
            married.TabStop = true;
            married.Text = "Married";
            married.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(437, 350);
            label11.Name = "label11";
            label11.Size = new Size(107, 20);
            label11.TabIndex = 35;
            label11.Text = "Mothers Name";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(437, 396);
            label10.Name = "label10";
            label10.Size = new Size(102, 20);
            label10.TabIndex = 34;
            label10.Text = "Father's Name";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(26, 350);
            label8.Name = "label8";
            label8.Size = new Size(35, 20);
            label8.TabIndex = 32;
            label8.Text = "Dist";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 305);
            label7.Name = "label7";
            label7.Size = new Size(43, 20);
            label7.TabIndex = 31;
            label7.Text = "State";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 260);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 30;
            label6.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 215);
            label5.Name = "label5";
            label5.Size = new Size(108, 20);
            label5.TabIndex = 29;
            label5.Text = "Phone Number";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 170);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 28;
            label4.Text = "DOB";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 125);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 27;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 80);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 26;
            label2.Text = "Account No.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(225, 17);
            label1.Name = "label1";
            label1.Size = new Size(134, 28);
            label1.TabIndex = 51;
            label1.Text = "Update Form";
            // 
            // delete
            // 
            delete.Location = new Point(195, 432);
            delete.Name = "delete";
            delete.Size = new Size(94, 29);
            delete.TabIndex = 52;
            delete.Text = "Delete";
            delete.UseVisualStyleBackColor = true;
            delete.Click += delete_Click;
            // 
            // details
            // 
            details.Location = new Point(437, 44);
            details.Name = "details";
            details.Size = new Size(94, 29);
            details.TabIndex = 53;
            details.Text = "Details";
            details.UseVisualStyleBackColor = true;
            details.Click += details_Click;
            // 
            // search
            // 
            search.Location = new Point(437, 96);
            search.Name = "search";
            search.Size = new Size(94, 29);
            search.TabIndex = 54;
            search.Text = "Search";
            search.UseVisualStyleBackColor = true;
            search.Click += search_Click;
            // 
            // datedob
            // 
            datedob.Location = new Point(143, 167);
            datedob.Name = "datedob";
            datedob.Size = new Size(260, 27);
            datedob.TabIndex = 55;
            // 
            // Updatesearch
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1061, 496);
            Controls.Add(datedob);
            Controls.Add(listView1);
            Controls.Add(search);
            Controls.Add(details);
            Controls.Add(delete);
            Controls.Add(label1);
            Controls.Add(dist);
            Controls.Add(state);
            Controls.Add(phonetxt);
            Controls.Add(updatebt);
            Controls.Add(address);
            Controls.Add(mother);
            Controls.Add(nametxt);
            Controls.Add(father);
            Controls.Add(acctext);
            Controls.Add(photoup);
            Controls.Add(profile);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "Updatesearch";
            Text = "Updatesearch";
            ((System.ComponentModel.ISupportInitialize)profile).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox dist;
        private ComboBox state;
        private MaskedTextBox phonetxt;
        private Button updatebt;
        private TextBox address;
        private TextBox mother;
        private TextBox nametxt;
        private TextBox father;
        private TextBox acctext;
        private Label photoup;
        private PictureBox profile;
        private GroupBox groupBox2;
        private RadioButton other;
        private RadioButton female;
        private RadioButton male;
        private GroupBox groupBox1;
        private RadioButton unmarried;
        private RadioButton married;
        private Label label11;
        private Label label10;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button delete;
        private Button details;
        private Button search;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private TextBox datedob;
    }
}