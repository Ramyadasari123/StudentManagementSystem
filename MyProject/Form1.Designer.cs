namespace MyProject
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
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tb_Name = new TextBox();
            tb_ID = new TextBox();
            tb_Marks = new TextBox();
            button2 = new Button();
            button3 = new Button();
            label4 = new Label();
            tb_Age = new TextBox();
            button4 = new Button();
            Find = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(452, 296);
            button1.Name = "button1";
            button1.Size = new Size(88, 29);
            button1.TabIndex = 0;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(244, 99);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 1;
            label1.Text = "Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(245, 24);
            label2.Name = "label2";
            label2.Size = new Size(24, 20);
            label2.TabIndex = 2;
            label2.Text = "ID";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(245, 154);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 3;
            label3.Text = "Marks";
            label3.Click += label3_Click;
            // 
            // tb_Name
            // 
            tb_Name.Location = new Point(341, 99);
            tb_Name.Name = "tb_Name";
            tb_Name.Size = new Size(390, 27);
            tb_Name.TabIndex = 4;
            tb_Name.TextChanged += textBox1_TextChanged;
            // 
            // tb_ID
            // 
            tb_ID.Location = new Point(294, 24);
            tb_ID.Name = "tb_ID";
            tb_ID.Size = new Size(167, 27);
            tb_ID.TabIndex = 5;
            tb_ID.TextChanged += textBox2_TextChanged;
            // 
            // tb_Marks
            // 
            tb_Marks.Location = new Point(341, 154);
            tb_Marks.Name = "tb_Marks";
            tb_Marks.Size = new Size(386, 27);
            tb_Marks.TabIndex = 6;
            // 
            // button2
            // 
            button2.Location = new Point(624, 296);
            button2.Name = "button2";
            button2.Size = new Size(107, 29);
            button2.TabIndex = 7;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(270, 296);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 8;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(245, 219);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 9;
            label4.Text = "Age";
            // 
            // tb_Age
            // 
            tb_Age.Location = new Point(341, 212);
            tb_Age.Name = "tb_Age";
            tb_Age.Size = new Size(384, 27);
            tb_Age.TabIndex = 10;
            // 
            // button4
            // 
            button4.Location = new Point(557, 22);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 11;
            button4.Text = "Search";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Find
            // 
            Find.Location = new Point(693, 24);
            Find.Name = "Find";
            Find.Size = new Size(94, 29);
            Find.TabIndex = 12;
            Find.Text = "Find";
            Find.UseVisualStyleBackColor = true;
            Find.Click += Find_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(976, 434);
            Controls.Add(Find);
            Controls.Add(button4);
            Controls.Add(tb_Age);
            Controls.Add(label4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(tb_Marks);
            Controls.Add(tb_ID);
            Controls.Add(tb_Name);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            TransparencyKey = Color.Black;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tb_Name;
        private TextBox tb_ID;
        private TextBox tb_Marks;
        private Button button2;
        private Button button3;
        private Label label4;
        private TextBox tb_Age;
        private Button button4;
        private Button Find;
    }
}
