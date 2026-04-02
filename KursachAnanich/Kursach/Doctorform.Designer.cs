namespace Kursach
{
    partial class Doctorform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Doctorform));
            Schedule = new DataGridView();
            FIO = new DataGridViewTextBoxColumn();
            Birthdate = new DataGridViewTextBoxColumn();
            Dis = new DataGridViewTextBoxColumn();
            All = new DataGridViewTextBoxColumn();
            Appointmentdate = new DataGridViewTextBoxColumn();
            Procedure = new DataGridViewTextBoxColumn();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)Schedule).BeginInit();
            SuspendLayout();
            // 
            // Schedule
            // 
            Schedule.BackgroundColor = Color.FromArgb(255, 192, 192);
            Schedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Schedule.Columns.AddRange(new DataGridViewColumn[] { FIO, Birthdate, Dis, All, Appointmentdate, Procedure });
            Schedule.Location = new Point(71, 102);
            Schedule.Name = "Schedule";
            Schedule.RowHeadersWidth = 51;
            Schedule.Size = new Size(958, 267);
            Schedule.TabIndex = 0;
            // 
            // FIO
            // 
            FIO.HeaderText = "ФИО";
            FIO.MinimumWidth = 6;
            FIO.Name = "FIO";
            FIO.Width = 250;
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
            Procedure.Width = 155;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Brown;
            label1.Location = new Point(452, 60);
            label1.Name = "label1";
            label1.Size = new Size(237, 39);
            label1.TabIndex = 2;
            label1.Text = "РАСПИСАНИЕ";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateTimePicker1.CalendarMonthBackground = Color.FromArgb(192, 255, 255);
            dateTimePicker1.CalendarTitleBackColor = Color.Brown;
            dateTimePicker1.CalendarTitleForeColor = Color.Brown;
            dateTimePicker1.CalendarTrailingForeColor = Color.IndianRed;
            dateTimePicker1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateTimePicker1.Location = new Point(373, 413);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(316, 30);
            dateTimePicker1.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 255);
            button1.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.RoyalBlue;
            button1.Location = new Point(360, 463);
            button1.Name = "button1";
            button1.Size = new Size(344, 29);
            button1.TabIndex = 4;
            button1.Text = "Показать расписание";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(192, 255, 255);
            button2.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.ForeColor = Color.RoyalBlue;
            button2.Location = new Point(12, 12);
            button2.Name = "button2";
            button2.Size = new Size(217, 29);
            button2.TabIndex = 5;
            button2.Text = "Список пациентов";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 255, 255);
            button3.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.ForeColor = Color.RoyalBlue;
            button3.Location = new Point(235, 12);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 6;
            button3.Text = "Выход";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(192, 255, 255);
            button4.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button4.ForeColor = Color.RoyalBlue;
            button4.Location = new Point(335, 12);
            button4.Name = "button4";
            button4.Size = new Size(214, 29);
            button4.TabIndex = 7;
            button4.Text = "Показать список";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // Doctorform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1101, 539);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Controls.Add(Schedule);
            Name = "Doctorform";
            Text = "Doctorform";
            Load += Doctorform_Load;
            ((System.ComponentModel.ISupportInitialize)Schedule).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Schedule;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private Button button2;
        private Button button3;
        private DataGridViewTextBoxColumn FIO;
        private DataGridViewTextBoxColumn Birthdate;
        private DataGridViewTextBoxColumn Dis;
        private DataGridViewTextBoxColumn All;
        private DataGridViewTextBoxColumn Appointmentdate;
        private DataGridViewTextBoxColumn Procedure;
        private Button button4;
    }
}