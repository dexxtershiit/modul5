using System;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private string operation = "";
        private bool isOperationClicked = false;

        public Form1()
        {
            InitializeComponent();
        }

        // Обработка нажатия на цифры
        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (txtDisplay.Text == "0" || isOperationClicked)
                txtDisplay.Text = btn.Text;
            else
                txtDisplay.Text += btn.Text;

            isOperationClicked = false;
        }

        // Обработка операций
        private void Operation_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            firstNumber = double.Parse(txtDisplay.Text);
            operation = btn.Text;
            isOperationClicked = true;
        }

        // Вычисление результата
        private void btnEqual_Click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(txtDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;
                case "/":
                    if (secondNumber != 0)
                        result = firstNumber / secondNumber;
                    else
                        MessageBox.Show("Деление на ноль невозможно.");
                    break;
            }

            txtDisplay.Text = result.ToString();
            isOperationClicked = true;
        }

        // Очистка дисплея
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            operation = "";
            isOperationClicked = false;
        }
    }
}
