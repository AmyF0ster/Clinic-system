namespace Kursach
{
    partial class Adminform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adminform));
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Plum;
            button1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(46, 184);
            button1.Name = "button1";
            button1.Size = new Size(278, 58);
            button1.TabIndex = 0;
            button1.Text = "Поиск и сортировка";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Plum;
            button2.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(46, 285);
            button2.Name = "button2";
            button2.Size = new Size(278, 58);
            button2.TabIndex = 1;
            button2.Text = "Редактирование";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Plum;
            button3.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(318, 492);
            button3.Name = "button3";
            button3.Size = new Size(319, 37);
            button3.TabIndex = 2;
            button3.Text = "Секретная кнопка";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Courier New", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(136, 99);
            label1.Name = "label1";
            label1.Size = new Size(99, 31);
            label1.TabIndex = 3;
            label1.Text = "Врачи";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Courier New", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(687, 99);
            label2.Name = "label2";
            label2.Size = new Size(150, 31);
            label2.TabIndex = 4;
            label2.Text = "Пациенты";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Courier New", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.FloralWhite;
            label3.Location = new Point(75, 24);
            label3.Name = "label3";
            label3.Size = new Size(817, 37);
            label3.TabIndex = 5;
            label3.Text = "Добро пожаловать, Ваше Величество, Админ";
            // 
            // button4
            // 
            button4.BackColor = Color.Plum;
            button4.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button4.Location = new Point(626, 184);
            button4.Name = "button4";
            button4.Size = new Size(278, 58);
            button4.TabIndex = 6;
            button4.Text = "Поиск и сортировка";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Plum;
            button5.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button5.Location = new Point(626, 285);
            button5.Name = "button5";
            button5.Size = new Size(278, 58);
            button5.TabIndex = 7;
            button5.Text = "Редактирование";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Plum;
            button6.Font = new Font("Courier New", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button6.Location = new Point(361, 422);
            button6.Name = "button6";
            button6.Size = new Size(230, 29);
            button6.TabIndex = 8;
            button6.Text = "Редактировать";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Courier New", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(373, 377);
            label4.Name = "label4";
            label4.Size = new Size(218, 31);
            label4.TabIndex = 9;
            label4.Text = "Пользователи";
            // 
            // Adminform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(955, 566);
            Controls.Add(label4);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Adminform";
            Text = "Adminform";
            Load += Adminform_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label label4;
    }
}