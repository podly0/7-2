using System.Diagnostics.Eventing.Reader;
using static System.Net.Mime.MediaTypeNames;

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
                decimal operand1 = Convert.ToDecimal(txtOperand1.Text);
                string operator1 = txtOperator.Text;
                decimal operand2 = Convert.ToDecimal(txtOperand2.Text);
                decimal result = Calculate(operand1, operator1, operand2);

                result = Math.Round(result, 4);
                txtResult.Text = result.ToString();
                txtOperand1.Focus();

            }



            catch (Exception ex)
            {

                if (IsValidData() == true)
                {
                    MessageBox.Show(ex.Message + "\n\n" +
                    ex.GetType().ToString() + "\n" +
                    ex.StackTrace, "Exception");
                }
            }

        }

        private bool IsValidData() 
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += IsDecimal(txtOperand1.Text, "operand1");

            errorMessage += IsWithinRange(txtOperand1.Text, "Operand 1", 0, 1000000);

            errorMessage += IsWithinRange(txtOperand2.Text, "Operand 2", 0, 1000000);

            errorMessage += IsOperator(txtOperator.Text, "operator1");

            errorMessage += IsValidOperation(txtOperator.Text, "operand2", txtOperator.Text, Convert.ToDecimal(txtOperand2.Text));

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        private string IsPresent(string value, string name) 
        {
            string msg = "";
            if (value == "") 
            {
                msg = name + " is a required field.\n";
            }
            return msg;
        }

        private string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!decimal.TryParse(value, out _))
            {
                msg = name + " must be valid decimal value.\n";
            }
            return msg;
        }

        private string IsWithinRange(string value, string name, decimal min, decimal max)
        {
            string msg = "";
            if (decimal.TryParse(value, out decimal number))
            {
                if (number < min || number > max)
                {
                    msg = name + " must be between" + min + " and " + max + ".\n";
                }
            }
            return msg;
        }

        private string IsOperator(string value, string name)
        {
            string msg = "";
            string[] Operator = { "+", "-", "*", "/", };
            if (txtOperator.Text != Operator[0] && txtOperator.Text != Operator[1] && txtOperator.Text != Operator[2] && txtOperator.Text != Operator[3])
            {
                msg = name + " must be a valid operator (+, -, *, /)\n";
            }    
            return msg;

        }

        private string IsValidOperation(string value, string name, string operator1, decimal operand2)
        {
            string msg = "";
            if ((operand2 == 0) & (operator1 == "/"))
            {
                msg = name + " cant dived by zero\n";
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