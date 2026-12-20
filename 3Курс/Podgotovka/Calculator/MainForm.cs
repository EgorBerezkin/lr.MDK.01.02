using System;
using System.Windows.Forms;

namespace Calculator
{
    public partial class MainForm : Form
    {
        private Calculators calculator = new Calculators();
        public MainForm()
        {
            InitializeComponent();
        }

        private double GetFirstNumber()
        {
            return Convert.ToDouble(txtFirstNumber.Text);
        }
        private double GetSecondNumber()
        {
            return Convert.ToDouble(txtSecondNumber.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            double a = GetFirstNumber();
            double b = GetSecondNumber();

            lblResult.Text = "Результат: " + calculator.Add(a,b);
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            double a = GetFirstNumber();
            double b = GetSecondNumber();

            lblResult.Text = "Результат: " + calculator.Subtract(a, b);
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            double a = GetFirstNumber();
            double b = GetSecondNumber();

            lblResult.Text = "Результат: " + calculator.Multiply(a, b);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            double a = GetFirstNumber();
            double b = GetSecondNumber();

            lblResult.Text = "Результат: " + calculator.Divide(a, b);
        }
    }
}
