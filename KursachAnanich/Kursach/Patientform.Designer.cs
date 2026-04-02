namespace Kursach
{
    partial class Patientform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Patientform));
            tabldoctors = new DataGridView();
            FIO = new DataGridViewTextBoxColumn();
            DateOfBirth = new DataGridViewTextBoxColumn();
            Speciality = new DataGridViewTextBoxColumn();
            menuStrip1 = new MenuStrip();
            SearchToolStripMenuItem = new ToolStripMenuItem();
            записьНаПриемToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)tabldoctors).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabldoctors
            // 
            tabldoctors.BackgroundColor = Color.FromArgb(224, 224, 224);
            tabldoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabldoctors.Columns.AddRange(new DataGridViewColumn[] { FIO, DateOfBirth, Speciality });
            tabldoctors.Location = new Point(150, 127);
            tabldoctors.Name = "tabldoctors";
            tabldoctors.RowHeadersWidth = 51;
            tabldoctors.Size = new Size(653, 284);
            tabldoctors.TabIndex = 0;
            tabldoctors.CellContentClick += tabldoctors_CellContentClick;
            // 
            // FIO
            // 
            FIO.HeaderText = "ФИО";
            FIO.MinimumWidth = 6;
            FIO.Name = "FIO";
            FIO.Width = 250;
            // 
            // DateOfBirth
            // 
            DateOfBirth.HeaderText = "Дата рождения";
            DateOfBirth.MinimumWidth = 6;
            DateOfBirth.Name = "DateOfBirth";
            DateOfBirth.Width = 150;
            // 
            // Speciality
            // 
            Speciality.HeaderText = "Специальность";
            Speciality.MinimumWidth = 6;
            Speciality.Name = "Speciality";
            Speciality.Width = 200;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(224, 224, 224);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { SearchToolStripMenuItem, записьНаПриемToolStripMenuItem, выходToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(919, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // SearchToolStripMenuItem
            // 
            SearchToolStripMenuItem.Name = "SearchToolStripMenuItem";
            SearchToolStripMenuItem.Size = new Size(164, 24);
            SearchToolStripMenuItem.Text = "Поиск и сортировка";
            SearchToolStripMenuItem.Click += SearchToolStripMenuItem_Click;
            // 
            // записьНаПриемToolStripMenuItem
            // 
            записьНаПриемToolStripMenuItem.Name = "записьНаПриемToolStripMenuItem";
            записьНаПриемToolStripMenuItem.Size = new Size(143, 24);
            записьНаПриемToolStripMenuItem.Text = "Запись на прием";
            записьНаПриемToolStripMenuItem.Click += AppointmentToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(67, 24);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += CloseToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(306, 69);
            label1.Name = "label1";
            label1.Size = new Size(337, 37);
            label1.TabIndex = 2;
            label1.Text = "Наши специалисты";
            // 
            // Patientform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(919, 498);
            Controls.Add(label1);
            Controls.Add(tabldoctors);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Patientform";
            Text = "Patientform";
            Load += Patientform_Load;
            ((System.ComponentModel.ISupportInitialize)tabldoctors).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView tabldoctors;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem SearchToolStripMenuItem;
        private ToolStripMenuItem записьНаПриемToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private DataGridViewTextBoxColumn FIO;
        private DataGridViewTextBoxColumn DateOfBirth;
        private DataGridViewTextBoxColumn Speciality;
        private Label label1;
    }
}