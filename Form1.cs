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
            }    
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                lblResult.Text = $"Результат: {num1 - num2}";
            }    
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstNumber.Clear();
            txtSecondNumber.Clear();
            lblResult.Text = "Результат: 0";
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
