namespace Kursach
{
    partial class PatientSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PatientSearch));
            dataGridView1 = new DataGridView();
            FIO = new DataGridViewTextBoxColumn();
            Birthdate = new DataGridViewTextBoxColumn();
            Dis = new DataGridViewTextBoxColumn();
            All = new DataGridViewTextBoxColumn();
            Appointmentdate = new DataGridViewTextBoxColumn();
            Procedure = new DataGridViewTextBoxColumn();
            label1 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            button2 = new Button();
            label9 = new Label();
            label10 = new Label();
            radioButton6 = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Pink;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { FIO, Birthdate, Dis, All, Appointmentdate, Procedure });
            dataGridView1.Location = new Point(23, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(878, 282);
            dataGridView1.TabIndex = 0;
            // 
            // FIO
            // 
            FIO.HeaderText = "ФИО";
            FIO.MinimumWidth = 6;
            FIO.Name = "FIO";
            FIO.Width = 200;
            // 
            // Birthdate
            // 
            Birthdate.HeaderText = "Дата рождения";
            Birthdate.MinimumWidth = 6;
            Birthdate.Name = "Birthdate";
            Birthdate.Width = 125;
            // 
            // Dis
            // 
            Dis.HeaderText = "Заболевание";
            Dis.MinimumWidth = 6;
            Dis.Name = "Dis";
            Dis.Width = 125;
            // 
            // All
            // 
            All.HeaderText = "Аллергия";
            All.MinimumWidth = 6;
            All.Name = "All";
            All.Width = 125;
            // 
            // Appointmentdate
            // 
            Appointmentdate.HeaderText = "Дата приема";
            Appointmentdate.MinimumWidth = 6;
            Appointmentdate.Name = "Appointmentdate";
            Appointmentdate.Width = 125;
            // 
            // Procedure
            // 
            Procedure.HeaderText = "Процедура";
            Procedure.MinimumWidth = 6;
            Procedure.Name = "Procedure";
            Procedure.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(1010, 12);
            label1.Name = "label1";
            label1.Size = new Size(195, 33);
            label1.TabIndex = 1;
            label1.Text = "Сортировка";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = Color.Transparent;
            radioButton1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton1.ForeColor = Color.DarkRed;
            radioButton1.Location = new Point(938, 68);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(223, 26);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "По дате рождения";
            radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.BackColor = Color.Transparent;
            radioButton2.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton2.ForeColor = Color.DarkRed;
            radioButton2.Location = new Point(938, 110);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(211, 26);
            radioButton2.TabIndex = 3;
            radioButton2.TabStop = true;
            radioButton2.Text = "По заболеваниям";
            radioButton2.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.BackColor = Color.Transparent;
            radioButton3.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton3.ForeColor = Color.DarkRed;
            radioButton3.Location = new Point(938, 154);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(175, 26);
            radioButton3.TabIndex = 4;
            radioButton3.TabStop = true;
            radioButton3.Text = "По аллергиям";
            radioButton3.UseVisualStyleBackColor = false;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.BackColor = Color.Transparent;
            radioButton4.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton4.ForeColor = Color.DarkRed;
            radioButton4.Location = new Point(938, 198);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(199, 26);
            radioButton4.TabIndex = 5;
            radioButton4.TabStop = true;
            radioButton4.Text = "По дате приема";
            radioButton4.UseVisualStyleBackColor = false;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.BackColor = Color.Transparent;
            radioButton5.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton5.ForeColor = Color.DarkRed;
            radioButton5.Location = new Point(938, 244);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(187, 26);
            radioButton5.TabIndex = 6;
            radioButton5.TabStop = true;
            radioButton5.Text = "По процедурам";
            radioButton5.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 192, 192);
            button1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.DarkRed;
            button1.Location = new Point(990, 326);
            button1.Name = "button1";
            button1.Size = new Size(171, 29);
            button1.TabIndex = 7;
            button1.Text = "Сортировать";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(193, 361);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(458, 27);
            textBox1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Courier New", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.DarkCyan;
            label2.Location = new Point(372, 312);
            label2.Name = "label2";
            label2.Size = new Size(105, 33);
            label2.TabIndex = 9;
            label2.Text = "Поиск";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(12, 361);
            label3.Name = "label3";
            label3.Size = new Size(46, 22);
            label3.TabIndex = 10;
            label3.Text = "ФИО";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(12, 402);
            label4.Name = "label4";
            label4.Size = new Size(166, 22);
            label4.TabIndex = 11;
            label4.Text = "Дата рождения";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.ForeColor = Color.DarkCyan;
            label5.Location = new Point(12, 443);
            label5.Name = "label5";
            label5.Size = new Size(142, 22);
            label5.TabIndex = 12;
            label5.Text = "Заболевание";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.ForeColor = Color.DarkCyan;
            label6.Location = new Point(12, 486);
            label6.Name = "label6";
            label6.Size = new Size(106, 22);
            label6.TabIndex = 13;
            label6.Text = "Аллергия";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.ForeColor = Color.DarkCyan;
            label7.Location = new Point(12, 573);
            label7.Name = "label7";
            label7.Size = new Size(118, 22);
            label7.TabIndex = 14;
            label7.Text = "Процедура";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label8.ForeColor = Color.DarkCyan;
            label8.Location = new Point(12, 533);
            label8.Name = "label8";
            label8.Size = new Size(142, 22);
            label8.TabIndex = 15;
            label8.Text = "Дата приема";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(193, 400);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(458, 27);
            textBox2.TabIndex = 16;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(193, 438);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(458, 27);
            textBox3.TabIndex = 17;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(193, 481);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(458, 27);
            textBox4.TabIndex = 18;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(193, 528);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(458, 27);
            textBox5.TabIndex = 19;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(193, 573);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(458, 27);
            textBox6.TabIndex = 20;
            // 
            // button2
            // 
            button2.BackColor = Color.PaleTurquoise;
            button2.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.ForeColor = Color.DarkCyan;
            button2.Location = new Point(362, 624);
            button2.Name = "button2";
            button2.Size = new Size(131, 36);
            button2.TabIndex = 21;
            button2.Text = "Искать";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label9.ForeColor = Color.Red;
            label9.Location = new Point(674, 404);
            label9.Name = "label9";
            label9.Size = new Size(0, 22);
            label9.TabIndex = 22;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(674, 531);
            label10.Name = "label10";
            label10.Size = new Size(0, 22);
            label10.TabIndex = 23;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.BackColor = Color.Transparent;
            radioButton6.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton6.ForeColor = Color.DarkRed;
            radioButton6.Location = new Point(938, 285);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(151, 26);
            radioButton6.TabIndex = 24;
            radioButton6.TabStop = true;
            radioButton6.Text = "По фамилии";
            radioButton6.UseVisualStyleBackColor = false;
            // 
            // PatientSearch
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1290, 672);
            Controls.Add(radioButton6);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(button2);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(radioButton5);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "PatientSearch";
            Text = "PatientSearch";
            Load += PatientSearch_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn FIO;
        private DataGridViewTextBoxColumn Birthdate;
        private DataGridViewTextBoxColumn Dis;
        private DataGridViewTextBoxColumn All;
        private DataGridViewTextBoxColumn Appointmentdate;
        private DataGridViewTextBoxColumn Procedure;
        private Label label1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private Button button1;
        private TextBox textBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Button button2;
        private Label label9;
        private Label label10;
        private RadioButton radioButton6;
    }
}