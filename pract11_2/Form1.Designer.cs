namespace pract11_2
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
            textBoxRe1 = new TextBox();
            textBoxIm1 = new TextBox();
            textBoxRe2 = new TextBox();
            textBoxIm2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            labelResult = new Label();
            SuspendLayout();
            // 
            // textBoxRe1
            // 
            textBoxRe1.Location = new Point(263, 110);
            textBoxRe1.Name = "textBoxRe1";
            textBoxRe1.Size = new Size(100, 23);
            textBoxRe1.TabIndex = 0;
            // 
            // textBoxIm1
            // 
            textBoxIm1.Location = new Point(263, 151);
            textBoxIm1.Name = "textBoxIm1";
            textBoxIm1.Size = new Size(100, 23);
            textBoxIm1.TabIndex = 1;
            // 
            // textBoxRe2
            // 
            textBoxRe2.Location = new Point(428, 110);
            textBoxRe2.Name = "textBoxRe2";
            textBoxRe2.Size = new Size(100, 23);
            textBoxRe2.TabIndex = 2;
            // 
            // textBoxIm2
            // 
            textBoxIm2.Location = new Point(428, 151);
            textBoxIm2.Name = "textBoxIm2";
            textBoxIm2.Size = new Size(100, 23);
            textBoxIm2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(177, 254);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(263, 254);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 5;
            button2.Text = "-";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(344, 254);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "*";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(425, 254);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 7;
            button4.Text = "/";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(506, 254);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 8;
            button5.Text = "Сопряжение";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(585, 254);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 9;
            button6.Text = "^x";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(666, 254);
            button7.Name = "button7";
            button7.Size = new Size(75, 23);
            button7.TabIndex = 10;
            button7.Text = "Корень";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(214, 328);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(36, 15);
            labelResult.TabIndex = 11;
            labelResult.Text = "ответ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResult);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxIm2);
            Controls.Add(textBoxRe2);
            Controls.Add(textBoxIm1);
            Controls.Add(textBoxRe1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxRe1;
        private TextBox textBoxIm1;
        private TextBox textBoxRe2;
        private TextBox textBoxIm2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Label labelResult;
    }
}
