using System;
using System.Windows.Forms;

namespace PracticeProject1_SimpleCalculator
{
    public partial class Form1 : Form
    {
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
            AttachEventHandlers();
        }

        private void AttachEventHandlers()
        {
            btn0.Click += Button_Click;
            btn1.Click += Button_Click;
            btn2.Click += Button_Click;
            btn3.Click += Button_Click;
            btn4.Click += Button_Click;
            btn5.Click += Button_Click;
            btn6.Click += Button_Click;
            btn7.Click += Button_Click;
            btn8.Click += Button_Click;
            btn9.Click += Button_Click;
            btndot.Click += Button_Click; // Added handler for the decimal point button!

            btnAdd.Click += Operator_Click;
            btnMinus.Click += Operator_Click;
            btnMultiply.Click += Operator_Click;
            btnDivide.Click += Operator_Click;

            btnC.Click += BtnClear_Click;
            btnEquals.Click += BtnEquals_Click;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            // If there's an error message or 0 on display, clear it first
            if (txtDisplay.Text == "0" || txtDisplay.Text == "Cannot divide by zero" || isOperationPerformed)
            {
                txtDisplay.Clear();
            }

            isOperationPerformed = false;
            Button button = (Button)sender;

            // Prevent adding multiple decimal points
            if (button.Text == "." && txtDisplay.Text.Contains("."))
                return;

            txtDisplay.Text = txtDisplay.Text + button.Text;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Safeguard if display currently shows an error text
            if (txtDisplay.Text == "Cannot divide by zero")
                return;

            if (resultValue != 0)
            {
                btnEquals.PerformClick();
                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                resultValue = Double.Parse(txtDisplay.Text);
                isOperationPerformed = true;
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            resultValue = 0;
            operationPerformed = "";
        }

        private void BtnEquals_Click(object sender, EventArgs e)
        {
            // If we are currently displaying an error, reset everything first
            if (txtDisplay.Text == "Cannot divide by zero")
            {
                BtnClear_Click(sender, e);
                return;
            }

            double secondValue = Double.Parse(txtDisplay.Text);

            switch (operationPerformed)
            {
                case "+":
                    txtDisplay.Text = (resultValue + secondValue).ToString();
                    break;
                case "-":
                    txtDisplay.Text = (resultValue - secondValue).ToString();
                    break;
                case "*":
                    txtDisplay.Text = (resultValue * secondValue).ToString();
                    break;
                case "/":
                    if (secondValue != 0)
                    {
                        txtDisplay.Text = (resultValue / secondValue).ToString();
                    }
                    else
                    {
                        txtDisplay.Text = "Cannot divide by zero";
                        return; // Exit early so we don't try to parse "Cannot divide by zero" below
                    }
                    break;
                default:
                    break;
            }
            resultValue = double.Parse(txtDisplay.Text);
            operationPerformed = "";
        }
    }
}