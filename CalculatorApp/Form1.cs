using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        // متغيرات حالة الآلة الحاسبة
        private double _storedValue = 0;         // القيمة المخزّنة قبل تنفيذ العملية
        private string _pendingOperator = null;   // العملية الحسابية المعلّقة (+ - * /)
        private bool _isNewEntry = true;           // هل الرقم القادم يبدأ إدخالاً جديداً

        public Form1()
        {
            InitializeComponent();
        }

        // ================= دوال تنسيق الأزرار (تُستخدم داخل InitializeComponent) =================

        private void SetupNumberButton(Button btn, string text, int x, int y)
        {
            btn.BackColor = Color.FromArgb(51, 51, 51);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 14F);
            btn.ForeColor = Color.White;
            btn.Location = new Point(x, y);
            btn.Size = new Size(68, 68);
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
            btn.Click += btnNumber_Click;
        }

        private void SetupOperatorButton(Button btn, string text, string opTag, int x, int y)
        {
            btn.BackColor = Color.FromArgb(255, 140, 0);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.Location = new Point(x, y);
            btn.Size = new Size(68, 68);
            btn.Text = text;
            btn.Tag = opTag;
            btn.UseVisualStyleBackColor = false;
            btn.Click += btnOperator_Click;
        }

        private void SetupFunctionButton(Button btn, string text, int x, int y)
        {
            btn.BackColor = Color.FromArgb(68, 68, 68);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 14F);
            btn.ForeColor = Color.White;
            btn.Location = new Point(x, y);
            btn.Size = new Size(68, 68);
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        // ================= أحداث الأزرار =================

        private void btnNumber_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            AppendDigit(btn.Text);
        }

        private void btnOperator_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            SetOperator((string)btn.Tag);
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (_isNewEntry)
            {
                txtDisplay.Text = "0.";
                _isNewEntry = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (_isNewEntry) return;

            if (txtDisplay.Text.Length > 1)
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            else
                txtDisplay.Text = "0";

            if (txtDisplay.Text == "-")
                txtDisplay.Text = "0";
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            double current = double.Parse(txtDisplay.Text, CultureInfo.InvariantCulture);
            txtDisplay.Text = TrimResult(current / 100);
            _isNewEntry = true;
        }

        private void btnNegate_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text == "0") return;

            txtDisplay.Text = txtDisplay.Text.StartsWith("-")
                ? txtDisplay.Text.Substring(1)
                : "-" + txtDisplay.Text;
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            Calculate();
            _pendingOperator = null;
            _isNewEntry = true;
        }

        // ================= منطق الآلة الحاسبة =================

        private void AppendDigit(string digit)
        {
            if (_isNewEntry || txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;
                _isNewEntry = false;
            }
            else if (txtDisplay.Text.Length < 15) // حد أقصى لعدد الخانات المعروضة
            {
                txtDisplay.Text += digit;
            }
        }

        private void SetOperator(string op)
        {
            if (!_isNewEntry)
                Calculate();

            _storedValue = double.Parse(txtDisplay.Text, CultureInfo.InvariantCulture);
            _pendingOperator = op;
            _isNewEntry = true;
        }

        private void Calculate()
        {
            if (_pendingOperator == null) return;

            double current = double.Parse(txtDisplay.Text, CultureInfo.InvariantCulture);
            double result;

            switch (_pendingOperator)
            {
                case "+":
                    result = _storedValue + current;
                    break;
                case "-":
                    result = _storedValue - current;
                    break;
                case "*":
                    result = _storedValue * current;
                    break;
                case "/":
                    if (current == 0)
                    {
                        MessageBox.Show("لا يمكن القسمة على صفر", "خطأ",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ClearAll();
                        return;
                    }
                    result = _storedValue / current;
                    break;
                default:
                    return;
            }

            txtDisplay.Text = TrimResult(result);
            _storedValue = result;
        }

        private void ClearAll()
        {
            txtDisplay.Text = "0";
            _storedValue = 0;
            _pendingOperator = null;
            _isNewEntry = true;
        }

        private string TrimResult(double value)
        {
            // تقريب النتيجة لتفادي أخطاء الفاصلة العائمة الطويلة عند العرض
            return Math.Round(value, 10).ToString(CultureInfo.InvariantCulture);
        }

        // ================= دعم لوحة المفاتيح =================

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                AppendDigit(e.KeyChar.ToString());
                e.Handled = true;
            }
            else if (e.KeyChar == '.')
            {
                btnDecimal_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyChar == '+' || e.KeyChar == '-' || e.KeyChar == '*' || e.KeyChar == '/')
            {
                SetOperator(e.KeyChar.ToString());
                e.Handled = true;
            }
            else if (e.KeyChar == '\r')
            {
                btnEquals_Click(sender, e);
                e.Handled = true;
            }
            else if (e.KeyChar == '\b')
            {
                btnBackspace_Click(sender, e);
                e.Handled = true;
            }
        }
    }
}
