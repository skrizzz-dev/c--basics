using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
    
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                lblResult.Text = $"Результат: {num1 + num2}";
                AddToHistory(num1, "+", num2, num1 + num2);
            }    
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                lblResult.Text = $"Результат: {num1 - num2}";
                AddToHistory(num1, "-", num2, num1 - num2);
            }    
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                lblResult.Text = $"Результат: {num1 * num2}";
                AddToHistory(num1, "x", num2, num1 * num2);
            }
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Деление на ноль нельзя!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lblResult.Text = $"Результат: {num1 / num2}";
                AddToHistory(num1, "÷", num2, num1 / num2);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstNumber.Clear();
            txtSecondNumber.Clear();
            lblResult.Text = "Результат: 0";
        }

        private void AddToHistory(double num1, string op, double num2, double result)
        {
            lstHistory.Items.Add($"{num1} {op} {num2} = {result}");
        }

        private bool TryParseNumbers(out double num1, out double num2)
        {
            num1 = 0;
            num2 = 0;

            if (!double.TryParse(txtFirstNumber.Text, out num1) ||
                !double.TryParse(txtSecondNumber.Text, out num2))
            {
                MessageBox.Show("Введите корректные числа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
