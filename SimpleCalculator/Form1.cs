namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (isValidData())
                { 
                    decimal operand1 = Convert.ToDecimal(txtOperand1.Text);
                    string operator1 = txtOperator.Text;
                    decimal operand2 = Convert.ToDecimal(txtOperand2.Text);
                    decimal result = Calculate(operand1, operator1, operand2);

                    result = Math.Round(result, 4);
                    txtResult.Text = result.ToString();
                    txtOperand1.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" +
                ex.GetType().ToString() + "\n" +
                ex.StackTrace, "Exception");
            }
        }

        private bool isValidData()
        {
            bool success = true;
            string errorMessage = "";

            // Validate Operand 1
            errorMessage += IsDecimal(txtOperand1.Text, "Operand 1");
            errorMessage += IsWithinRange(txtOperand1.Text, "Operand 1", 0, 1000000);

            // Validate Operand 2
            errorMessage += IsDecimal(txtOperand2.Text, "Operand 2");
            errorMessage += IsWithinRange(txtOperand2.Text, "Operand 2", 0, 1000000);

            // Validate Operator
            errorMessage += isOperator(txtOperator.Text, "Operator");

            // Validate Operation
            errorMessage += isValidOperaton(txtOperator.Text, txtOperand2.Text);

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }
        private string IsPresent (string value, string name)
        {
            string msg = "";
            if (value == "")
            {
                msg = name + " is a required field.\n";
            }
            return msg;
        }

        private string IsDecimal (string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = name + " must be a valid decimal value\n";
            }
            return msg;
        }

        private string IsWithinRange(string value, string name, decimal min, decimal max)
        {
            string msg = "";
            if (Decimal.TryParse(value, out decimal number))
            {
                if (number < min || number > max)
                {
                    msg = name + " must be between " + min + " and " + max + ".\n";
                }
            }
            return msg;
        }

        private string isOperator(string value, string name)
        {
            string msg = "";
            string[] opperand = { "+", "-", "*", "/" };
            if (txtOperator.Text != opperand[0] && txtOperator.Text != opperand[1] && txtOperator.Text != opperand[2] && txtOperator.Text != opperand[3])
            {
                msg = name + " must be +, -, *, or /.\n";
            }
            return msg;
        }

        private string isValidOperaton(string value, string name)
        {
            string msg = "";
            if (txtOperand2.Text == "0" && txtOperator.Text == "/")
            {
                msg = txtOperand1.Text + " cannot be divided by 0.\n";
            }
            return msg;
        }

        private decimal Calculate(decimal operand1, string operator1, decimal operand2)
        {
            decimal result = 0;
            if (operator1 == "+")
                result = operand1 + operand2;
            else if (operator1 == "-")
                result = operand1 - operand2;
            else if (operator1 == "*")
                result = operand1 * operand2;
            else if (operator1 == "/")
                result = operand1 / operand2;
            return result;
        }

        private void ClearResult(object sender, EventArgs e)
        {
            txtResult.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}