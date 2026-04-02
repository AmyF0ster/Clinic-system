namespace Kursach
{
    partial class DoctorSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DoctorSearch));
            dataGridView1 = new DataGridView();
            FIO = new DataGridViewTextBoxColumn();
            BirthDateCol = new DataGridViewTextBoxColumn();
            Speciality = new DataGridViewTextBoxColumn();
            label1 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            button1 = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button2 = new Button();
            button3 = new Button();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(224, 224, 224);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { FIO, BirthDateCol, Speciality });
            dataGridView1.Location = new Point(51, 25);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(653, 230);
            dataGridView1.TabIndex = 0;
            // 
            // FIO
            // 
            FIO.HeaderText = "ФИО";
            FIO.MinimumWidth = 6;
            FIO.Name = "FIO";
            FIO.Width = 250;
            // 
            // BirthDateCol
            // 
            BirthDateCol.HeaderText = "Дата рождения";
            BirthDateCol.MinimumWidth = 6;
            BirthDateCol.Name = "BirthDateCol";
            BirthDateCol.Width = 150;
            // 
            // Speciality
            // 
            Speciality.HeaderText = "Специальность";
            Speciality.MinimumWidth = 6;
            Speciality.Name = "Speciality";
            Speciality.Width = 200;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(808, 25);
            label1.Name = "label1";
            label1.Size = new Size(184, 31);
            label1.TabIndex = 1;
            label1.Text = "Сортировка";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = Color.Transparent;
            radioButton1.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton1.Location = new Point(771, 76);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(257, 29);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "По дате рождения";
            radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.BackColor = Color.Transparent;
            radioButton2.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton2.Location = new Point(771, 111);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(187, 29);
            radioButton2.TabIndex = 3;
            radioButton2.TabStop = true;
            radioButton2.Text = "По алфавиту";
            radioButton2.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.BackColor = Color.Transparent;
            radioButton3.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            radioButton3.Location = new Point(771, 146);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(257, 29);
            radioButton3.TabIndex = 4;
            radioButton3.TabStop = true;
            radioButton3.Text = "По специальности";
            radioButton3.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(803, 192);
            button1.Name = "button1";
            button1.Size = new Size(189, 29);
            button1.TabIndex = 5;
            button1.Text = "Сортировать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Courier New", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(368, 280);
            label2.Name = "label2";
            label2.Size = new Size(99, 31);
            label2.TabIndex = 6;
            label2.Text = "Поиск";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(235, 334);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(362, 27);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(235, 381);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(362, 27);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(235, 426);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(362, 27);
            textBox3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(28, 383);
            label3.Name = "label3";
            label3.Size = new Size(194, 25);
            label3.TabIndex = 10;
            label3.Text = "Дата рождения";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(28, 428);
            label4.Name = "label4";
            label4.Size = new Size(194, 25);
            label4.TabIndex = 11;
            label4.Text = "Специальность";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(28, 334);
            label5.Name = "label5";
            label5.Size = new Size(54, 25);
            label5.TabIndex = 12;
            label5.Text = "ФИО";
            // 
            // button2
            // 
            button2.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(368, 482);
            button2.Name = "button2";
            button2.Size = new Size(112, 29);
            button2.TabIndex = 13;
            button2.Text = "Искать";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(808, 482);
            button3.Name = "button3";
            button3.Size = new Size(147, 29);
            button3.TabIndex = 14;
            button3.Text = "Назад";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.ForeColor = Color.Red;
            label6.Location = new Point(612, 383);
            label6.Name = "label6";
            label6.Size = new Size(0, 25);
            label6.TabIndex = 15;
            // 
            // DoctorSearch
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1090, 523);
            Controls.Add(label6);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "DoctorSearch";
            Text = "DoctorSearch";
            Load += DoctorSearch_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private Button button1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button2;
        private Button button3;
        private Label label6;
        private DataGridViewTextBoxColumn FIO;
        private DataGridViewTextBoxColumn BirthDateCol;
        private DataGridViewTextBoxColumn Speciality;
    }
}