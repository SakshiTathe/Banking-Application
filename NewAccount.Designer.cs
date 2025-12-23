namespace bankingapp
{
    partial class NewAccount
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            groupBox1 = new GroupBox();
            unmarried = new RadioButton();
            married = new RadioButton();
            groupBox2 = new GroupBox();
            other = new RadioButton();
            female = new RadioButton();
            male = new RadioButton();
            profile = new PictureBox();
            photoup = new Label();
            acctext = new TextBox();
            father = new TextBox();
            nametxt = new TextBox();
            mother = new TextBox();
            address = new TextBox();
            save = new Button();
            dob = new DateTimePicker();
            phonetxt = new MaskedTextBox();
            state = new ComboBox();
            dist = new ComboBox();
            balance = new NumericUpDown();
            label12 = new Label();
            datecu = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)profile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)balance).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(45, 36);
            label1.Name = "label1";
            label1.Size = new Size(337, 25);
            label1.TabIndex = 0;
            label1.Text = "Add New Customer Information";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 80);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 1;
            label2.Text = "Account No.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 125);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 2;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 170);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 3;
            label4.Text = "DOB";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 215);
            label5.Name = "label5";
            label5.Size = new Size(108, 20);
            label5.TabIndex = 4;
            label5.Text = "Phone Number";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(45, 260);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 5;
            label6.Text = "Address";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(45, 325);
            label7.Name = "label7";
            label7.Size = new Size(43, 20);
            label7.TabIndex = 6;
            label7.Text = "State";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(45, 370);
            label8.Name = "label8";
            label8.Size = new Size(35, 20);
            label8.TabIndex = 7;
            label8.Text = "Dist";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(45, 415);
            label9.Name = "label9";
            label9.Size = new Size(61, 20);
            label9.TabIndex = 8;
            label9.Text = "Balance";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(456, 396);
            label10.Name = "label10";
            label10.Size = new Size(102, 20);
            label10.TabIndex = 9;
            label10.Text = "Father's Name";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(456, 350);
            label11.Name = "label11";
            label11.Size = new Size(107, 20);
            label11.TabIndex = 10;
            label11.Text = "Mothers Name";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(unmarried);
            groupBox1.Controls.Add(married);
            groupBox1.Location = new Point(456, 263);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(316, 70);
            groupBox1.TabIndex = 11;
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
            // groupBox2
            // 
            groupBox2.Controls.Add(other);
            groupBox2.Controls.Add(female);
            groupBox2.Controls.Add(male);
            groupBox2.Location = new Point(462, 170);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(316, 78);
            groupBox2.TabIndex = 12;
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
            // profile
            // 
            profile.Location = new Point(633, 17);
            profile.Name = "profile";
            profile.Size = new Size(139, 128);
            profile.TabIndex = 13;
            profile.TabStop = false;
            // 
            // photoup
            // 
            photoup.AutoSize = true;
            photoup.Location = new Point(653, 152);
            photoup.Name = "photoup";
            photoup.Size = new Size(101, 20);
            photoup.TabIndex = 14;
            photoup.Text = "Upload Photo";
            photoup.Click += photoup_Click;
            // 
            // acctext
            // 
            acctext.Location = new Point(162, 78);
            acctext.Name = "acctext";
            acctext.Size = new Size(260, 27);
            acctext.TabIndex = 15;
            // 
            // father
            // 
            father.Location = new Point(596, 396);
            father.Name = "father";
            father.Size = new Size(260, 27);
            father.TabIndex = 16;
            // 
            // nametxt
            // 
            nametxt.Location = new Point(162, 125);
            nametxt.Name = "nametxt";
            nametxt.Size = new Size(260, 27);
            nametxt.TabIndex = 17;
            // 
            // mother
            // 
            mother.Location = new Point(596, 350);
            mother.Name = "mother";
            mother.Size = new Size(260, 27);
            mother.TabIndex = 18;
            // 
            // address
            // 
            address.Location = new Point(162, 245);
            address.Multiline = true;
            address.Name = "address";
            address.Size = new Size(260, 72);
            address.TabIndex = 19;
            // 
            // save
            // 
            save.Location = new Point(390, 425);
            save.Name = "save";
            save.Size = new Size(94, 29);
            save.TabIndex = 20;
            save.Text = "Save";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // dob
            // 
            dob.Location = new Point(162, 165);
            dob.Name = "dob";
            dob.Size = new Size(260, 27);
            dob.TabIndex = 21;
            // 
            // phonetxt
            // 
            phonetxt.Location = new Point(162, 212);
            phonetxt.Mask = "0000000000";
            phonetxt.Name = "phonetxt";
            phonetxt.Size = new Size(260, 27);
            phonetxt.TabIndex = 22;
            // 
            // state
            // 
            state.FormattingEnabled = true;
            state.Location = new Point(162, 325);
            state.Name = "state";
            state.Size = new Size(260, 28);
            state.TabIndex = 23;
            state.SelectedIndexChanged += state_SelectedIndexChanged;
            // 
            // dist
            // 
            dist.FormattingEnabled = true;
            dist.Location = new Point(162, 370);
            dist.Name = "dist";
            dist.Size = new Size(260, 28);
            dist.TabIndex = 24;
            // 
            // balance
            // 
            balance.Location = new Point(162, 415);
            balance.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            balance.Name = "balance";
            balance.Size = new Size(150, 27);
            balance.TabIndex = 25;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(468, 78);
            label12.Name = "label12";
            label12.Size = new Size(93, 20);
            label12.TabIndex = 26;
            label12.Text = "Current Date";
            // 
            // datecu
            // 
            datecu.AutoSize = true;
            datecu.Location = new Point(468, 113);
            datecu.Name = "datecu";
            datecu.Size = new Size(39, 20);
            datecu.TabIndex = 27;
            datecu.Text = "date";
            // 
            // NewAccount
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 476);
            Controls.Add(datecu);
            Controls.Add(label12);
            Controls.Add(balance);
            Controls.Add(dist);
            Controls.Add(state);
            Controls.Add(phonetxt);
            Controls.Add(dob);
            Controls.Add(save);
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
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "NewAccount";
            Text = "NewAccount";
            Load += NewAccount_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)profile).EndInit();
            ((System.ComponentModel.ISupportInitialize)balance).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private GroupBox groupBox1;
        private RadioButton unmarried;
        private RadioButton married;
        private GroupBox groupBox2;
        private RadioButton female;
        private RadioButton male;
        private RadioButton other;
        private PictureBox profile;
        private Label photoup;
        private TextBox acctext;
        private TextBox father;
        private TextBox nametxt;
        private TextBox mother;
        private TextBox address;
        private Button save;
        private DateTimePicker dob;
        private MaskedTextBox phonetxt;
        private ComboBox state;
        private ComboBox dist;
        private NumericUpDown balance;
        private Label label12;
        private Label datecu;
    }
}