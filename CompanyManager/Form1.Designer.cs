namespace CompanyManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            bindingNhanVien = new BindingSource(components);
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            groupBox2 = new GroupBox();
            label5 = new Label();
            salary = new TextBox();
            gender = new ComboBox();
            label4 = new Label();
            label1 = new Label();
            date = new DateTimePicker();
            chucvu = new TextBox();
            name = new TextBox();
            id = new TextBox();
            label3 = new Label();
            label2 = new Label();
            asda = new Label();
            dgv = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingNhanVien).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgv);
            groupBox1.Location = new Point(21, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(943, 310);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button4
            // 
            button4.Location = new Point(852, 464);
            button4.Name = "button4";
            button4.Size = new Size(75, 31);
            button4.TabIndex = 10;
            button4.Tag = "delete";
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(852, 525);
            button3.Name = "button3";
            button3.Size = new Size(75, 28);
            button3.TabIndex = 9;
            button3.Tag = "run";
            button3.Text = "Run";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(852, 407);
            button2.Name = "button2";
            button2.Size = new Size(75, 26);
            button2.TabIndex = 8;
            button2.Tag = "edit";
            button2.Text = "Edit";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(852, 356);
            button1.Name = "button1";
            button1.Size = new Size(75, 30);
            button1.TabIndex = 7;
            button1.Tag = "add";
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(salary);
            groupBox2.Controls.Add(gender);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(date);
            groupBox2.Controls.Add(chucvu);
            groupBox2.Controls.Add(name);
            groupBox2.Controls.Add(id);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(asda);
            groupBox2.Location = new Point(21, 346);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(770, 207);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(360, 104);
            label5.Name = "label5";
            label5.Size = new Size(54, 17);
            label5.TabIndex = 12;
            label5.Text = "Chức vụ";
            // 
            // salary
            // 
            salary.Location = new Point(450, 151);
            salary.Name = "salary";
            salary.Size = new Size(200, 25);
            salary.TabIndex = 11;
            salary.Tag = "salary";
            // 
            // gender
            // 
            gender.FormattingEnabled = true;
            gender.Items.AddRange(new object[] { "Nam", "Nữ", "LGBT", "Đéo ra con người" });
            gender.Location = new Point(114, 149);
            gender.Name = "gender";
            gender.Size = new Size(96, 25);
            gender.TabIndex = 10;
            gender.Tag = "gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(360, 154);
            label4.Name = "label4";
            label4.Size = new Size(70, 17);
            label4.TabIndex = 9;
            label4.Text = "TIền lương";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 154);
            label1.Name = "label1";
            label1.Size = new Size(56, 17);
            label1.TabIndex = 8;
            label1.Text = "Giới tính";
            // 
            // date
            // 
            date.Format = DateTimePickerFormat.Short;
            date.Location = new Point(450, 43);
            date.Name = "date";
            date.Size = new Size(141, 25);
            date.TabIndex = 6;
            date.Tag = "date";
            // 
            // chucvu
            // 
            chucvu.Location = new Point(450, 99);
            chucvu.Name = "chucvu";
            chucvu.Size = new Size(200, 25);
            chucvu.TabIndex = 5;
            chucvu.Tag = "chucvu";
            // 
            // name
            // 
            name.Location = new Point(114, 96);
            name.Name = "name";
            name.Size = new Size(200, 25);
            name.TabIndex = 4;
            name.Tag = "name";
            // 
            // id
            // 
            id.Location = new Point(114, 43);
            id.Name = "id";
            id.Size = new Size(200, 25);
            id.TabIndex = 3;
            id.Tag = "id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(360, 46);
            label3.Name = "label3";
            label3.Size = new Size(66, 17);
            label3.TabIndex = 2;
            label3.Text = "Ngày sinh";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 99);
            label2.Name = "label2";
            label2.Size = new Size(28, 17);
            label2.TabIndex = 1;
            label2.Text = "Tên";
            // 
            // asda
            // 
            asda.AutoSize = true;
            asda.Location = new Point(35, 46);
            asda.Name = "asda";
            asda.Size = new Size(19, 17);
            asda.TabIndex = 0;
            asda.Text = "Id";
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(199, 125);
            dgv.Name = "dgv";
            dgv.Size = new Size(551, 150);
            dgv.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 624);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bindingNhanVien).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            //test
            //this.Load += new System.EventHandler(this.Form1_Load);
        }

        #endregion

        private GroupBox groupBox1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private GroupBox groupBox2;
        private Label label5;
        private TextBox salary;
        private ComboBox gender;
        private Label label4;
        private Label label1;
        private DateTimePicker date;
        private TextBox chucvu;
        private TextBox name;
        private TextBox id;
        private Label label3;
        private Label label2;
        private Label asda;
        private BindingSource bindingNhanVien;
        private DataGridView dgv;
    }
}
