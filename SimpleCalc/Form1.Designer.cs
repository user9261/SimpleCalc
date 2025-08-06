namespace SimpleCalc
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
            input1TextBox = new TextBox();
            pluslabel = new Label();
            input2TextBox = new TextBox();
            equalLabel = new Label();
            answerTextBox = new TextBox();
            CalcButton = new Button();
            SuspendLayout();
            // 
            // input1TextBox
            // 
            input1TextBox.Location = new Point(29, 21);
            input1TextBox.Name = "input1TextBox";
            input1TextBox.Size = new Size(125, 27);
            input1TextBox.TabIndex = 0;
            // 
            // pluslabel
            // 
            pluslabel.AutoSize = true;
            pluslabel.Location = new Point(164, 24);
            pluslabel.Name = "pluslabel";
            pluslabel.Size = new Size(19, 20);
            pluslabel.TabIndex = 1;
            pluslabel.Text = "+";
            // 
            // input2TextBox
            // 
            input2TextBox.Location = new Point(192, 21);
            input2TextBox.Name = "input2TextBox";
            input2TextBox.Size = new Size(125, 27);
            input2TextBox.TabIndex = 2;
            // 
            // equalLabel
            // 
            equalLabel.AutoSize = true;
            equalLabel.Location = new Point(335, 24);
            equalLabel.Name = "equalLabel";
            equalLabel.Size = new Size(19, 20);
            equalLabel.TabIndex = 3;
            equalLabel.Text = "=";
            // 
            // answerTextBox
            // 
            answerTextBox.Location = new Point(376, 22);
            answerTextBox.Name = "answerTextBox";
            answerTextBox.Size = new Size(125, 27);
            answerTextBox.TabIndex = 4;
            // 
            // CalcButton
            // 
            CalcButton.BackColor = Color.Silver;
            CalcButton.ForeColor = SystemColors.Desktop;
            CalcButton.Location = new Point(29, 77);
            CalcButton.Name = "CalcButton";
            CalcButton.Size = new Size(478, 29);
            CalcButton.TabIndex = 5;
            CalcButton.Text = "計算する";
            CalcButton.UseVisualStyleBackColor = false;
            CalcButton.Click += CalcButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(535, 132);
            Controls.Add(CalcButton);
            Controls.Add(answerTextBox);
            Controls.Add(equalLabel);
            Controls.Add(input2TextBox);
            Controls.Add(pluslabel);
            Controls.Add(input1TextBox);
            Name = "Form1";
            Text = "簡単計算プログラム";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox input1TextBox;
        private Label pluslabel;
        private TextBox input2TextBox;
        private Label equalLabel;
        private TextBox answerTextBox;
        private Button CalcButton;
    }
}
