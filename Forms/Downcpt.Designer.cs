namespace WBGLXT
{
    partial class Downcpt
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 14F);
            label1.Location = new Point(99, 104);
            label1.Name = "label1";
            label1.Size = new Size(127, 36);
            label1.TabIndex = 0;
            label1.Text = "座位号：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 14F);
            label2.Location = new Point(127, 176);
            label2.Name = "label2";
            label2.Size = new Size(99, 36);
            label2.TabIndex = 1;
            label2.Text = "时长：";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Microsoft YaHei UI", 14F);
            textBox1.Location = new Point(253, 104);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(107, 43);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Microsoft YaHei UI", 14F);
            textBox2.Location = new Point(253, 175);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(107, 43);
            textBox2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            button1.Location = new Point(99, 271);
            button1.Name = "button1";
            button1.Size = new Size(140, 59);
            button1.TabIndex = 4;
            button1.Text = "确定";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            button2.Location = new Point(286, 271);
            button2.Name = "button2";
            button2.Size = new Size(140, 59);
            button2.TabIndex = 5;
            button2.Text = "退出";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 14F);
            label3.Location = new Point(366, 178);
            label3.Name = "label3";
            label3.Size = new Size(71, 36);
            label3.TabIndex = 6;
            label3.Text = "分钟";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(393, 89);
            label4.Name = "label4";
            label4.Size = new Size(63, 24);
            label4.TabIndex = 7;
            label4.Text = "label4";
            // 
            // Downcpt
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 412);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Downcpt";
            Text = "下机";
            FormClosing += Downcpt_FormClosing;
            FormClosed += Downcpt_FormClosed;
            Load += Downcpt_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private Label label3;
        private Label label4;
    }
}