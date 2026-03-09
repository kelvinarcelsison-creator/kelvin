namespace WinFormsApp1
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
            txtFirstNumber = new TextBox();
            txtSecondNumber = new TextBox();
            lblResult = new Label();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnDivision = new Button();
            btnMultiply = new Button();
            btnClear = new Button();
            btnModulus = new Button();
            SuspendLayout();
            // 
            // txtFirstNumber
            // 
            txtFirstNumber.Location = new Point(66, 48);
            txtFirstNumber.Name = "txtFirstNumber";
            txtFirstNumber.Size = new Size(168, 23);
            txtFirstNumber.TabIndex = 0;
            txtFirstNumber.TextChanged += textBox1_TextChanged;
            // 
            // txtSecondNumber
            // 
            txtSecondNumber.Location = new Point(66, 77);
            txtSecondNumber.Name = "txtSecondNumber";
            txtSecondNumber.Size = new Size(168, 23);
            txtSecondNumber.TabIndex = 1;
            txtSecondNumber.TextChanged += textBox2_TextChanged;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(66, 115);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(39, 15);
            lblResult.TabIndex = 2;
            lblResult.Text = "Result";
            lblResult.Click += lblResult_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(66, 160);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "+ Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(147, 160);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(75, 23);
            btnSubtract.TabIndex = 4;
            btnSubtract.Text = "- subtract";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btnDivision
            // 
            btnDivision.Location = new Point(147, 189);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(75, 23);
            btnDivision.TabIndex = 6;
            btnDivision.Text = "/Division";
            btnDivision.UseVisualStyleBackColor = true;
            btnDivision.Click += btnDivision_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(66, 189);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(75, 23);
            btnMultiply.TabIndex = 5;
            btnMultiply.Text = "*Multiply";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(147, 218);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 8;
            btnClear.Text = "clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnModulus
            // 
            btnModulus.Location = new Point(66, 218);
            btnModulus.Name = "btnModulus";
            btnModulus.Size = new Size(75, 23);
            btnModulus.TabIndex = 7;
            btnModulus.Text = "%Modulus";
            btnModulus.UseVisualStyleBackColor = true;
            btnModulus.Click += btnModulus_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(292, 329);
            Controls.Add(btnClear);
            Controls.Add(btnModulus);
            Controls.Add(btnDivision);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(lblResult);
            Controls.Add(txtSecondNumber);
            Controls.Add(txtFirstNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private Label lblResult;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnDivision;
        private Button btnMultiply;
        private Button btnClear;
        private Button btnModulus;
    }
}
