namespace DeliveryDiscount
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
            richTextBox1 = new RichTextBox();
            nameBox = new TextBox();
            priceBox = new TextBox();
            numberBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            totalBox = new TextBox();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            notifyIcon1 = new NotifyIcon(components);
            richTextBox2 = new RichTextBox();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            richTextBox1.Location = new Point(76, 25);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(356, 274);
            richTextBox1.TabIndex = 7;
            richTextBox1.Text = "";
            // 
            // nameBox
            // 
            nameBox.Location = new Point(175, 316);
            nameBox.Name = "nameBox";
            nameBox.Size = new Size(100, 23);
            nameBox.TabIndex = 1;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(175, 415);
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(100, 23);
            priceBox.TabIndex = 3;
            // 
            // numberBox
            // 
            numberBox.Location = new Point(175, 367);
            numberBox.Name = "numberBox";
            numberBox.Size = new Size(100, 23);
            numberBox.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 319);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 4;
            label1.Text = "品名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(94, 418);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 5;
            label2.Text = "單價";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 370);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 6;
            label3.Text = "數量";
            // 
            // totalBox
            // 
            totalBox.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            totalBox.Location = new Point(420, 326);
            totalBox.Name = "totalBox";
            totalBox.Size = new Size(100, 28);
            totalBox.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(338, 333);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 8;
            label4.Text = "折扣後總價";
            // 
            // button1
            // 
            button1.Location = new Point(606, 384);
            button1.Name = "button1";
            button1.Size = new Size(100, 35);
            button1.TabIndex = 6;
            button1.Text = "計算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(420, 384);
            button2.Name = "button2";
            button2.Size = new Size(100, 35);
            button2.TabIndex = 5;
            button2.Text = "確認";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // richTextBox2
            // 
            richTextBox2.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            richTextBox2.Location = new Point(474, 25);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(356, 274);
            richTextBox2.TabIndex = 9;
            richTextBox2.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(911, 471);
            Controls.Add(richTextBox2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(totalBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numberBox);
            Controls.Add(priceBox);
            Controls.Add(nameBox);
            Controls.Add(richTextBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private TextBox nameBox;
        private TextBox priceBox;
        private TextBox numberBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox totalBox;
        private Label label4;
        private Button button1;
        private Button button2;
        private NotifyIcon notifyIcon1;
        private RichTextBox richTextBox2;
    }
}
