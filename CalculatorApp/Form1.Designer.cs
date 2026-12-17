namespace CalculatorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnNegate = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnDecimal = new System.Windows.Forms.Button();
            this.btnEquals = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ---------- شاشة العرض ----------
            this.txtDisplay.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.txtDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI Light", 28F);
            this.txtDisplay.ForeColor = System.Drawing.Color.White;
            this.txtDisplay.Location = new System.Drawing.Point(12, 20);
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.Size = new System.Drawing.Size(296, 55);
            this.txtDisplay.TabStop = false;
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDisplay.Text = "0";

            // ---------- الصف الأول: مسح / رجوع / نسبة مئوية / قسمة ----------
            this.SetupFunctionButton(this.btnClear, "C", 12, 90);
            this.btnClear.Click += this.btnClear_Click;

            this.SetupFunctionButton(this.btnBackspace, "⌫", 88, 90);
            this.btnBackspace.Click += this.btnBackspace_Click;

            this.SetupFunctionButton(this.btnPercent, "%", 164, 90);
            this.btnPercent.Click += this.btnPercent_Click;

            this.SetupOperatorButton(this.btnDivide, "÷", "/", 240, 90);

            // ---------- الصف الثاني: 7 8 9 × ----------
            this.SetupNumberButton(this.btn7, "7", 12, 166);
            this.SetupNumberButton(this.btn8, "8", 88, 166);
            this.SetupNumberButton(this.btn9, "9", 164, 166);
            this.SetupOperatorButton(this.btnMultiply, "×", "*", 240, 166);

            // ---------- الصف الثالث: 4 5 6 − ----------
            this.SetupNumberButton(this.btn4, "4", 12, 242);
            this.SetupNumberButton(this.btn5, "5", 88, 242);
            this.SetupNumberButton(this.btn6, "6", 164, 242);
            this.SetupOperatorButton(this.btnSubtract, "−", "-", 240, 242);

            // ---------- الصف الرابع: 1 2 3 + ----------
            this.SetupNumberButton(this.btn1, "1", 12, 318);
            this.SetupNumberButton(this.btn2, "2", 88, 318);
            this.SetupNumberButton(this.btn3, "3", 164, 318);
            this.SetupOperatorButton(this.btnAdd, "+", "+", 240, 318);

            // ---------- الصف الخامس: ± 0 . = ----------
            this.SetupFunctionButton(this.btnNegate, "±", 12, 394);
            this.btnNegate.Click += this.btnNegate_Click;

            this.SetupNumberButton(this.btn0, "0", 88, 394);

            this.SetupFunctionButton(this.btnDecimal, ".", 164, 394);
            this.btnDecimal.Click += this.btnDecimal_Click;

            this.btnEquals.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnEquals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquals.FlatAppearance.BorderSize = 0;
            this.btnEquals.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnEquals.ForeColor = System.Drawing.Color.White;
            this.btnEquals.Location = new System.Drawing.Point(240, 394);
            this.btnEquals.Size = new System.Drawing.Size(68, 68);
            this.btnEquals.Text = "=";
            this.btnEquals.UseVisualStyleBackColor = false;
            this.btnEquals.Click += this.btnEquals_Click;

            // ---------- إعدادات النموذج (الفورم) نفسه ----------
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.ClientSize = new System.Drawing.Size(320, 480);

            this.Controls.Add(this.txtDisplay);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnBackspace);
            this.Controls.Add(this.btnPercent);
            this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnNegate);
            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btnDecimal);
            this.Controls.Add(this.btnEquals);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الآلة الحاسبة - Calculator";
            this.KeyPress += this.Form1_KeyPress;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnNegate;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Button btnEquals;
    }
}
