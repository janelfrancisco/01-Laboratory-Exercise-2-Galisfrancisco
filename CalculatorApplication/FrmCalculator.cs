using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    public partial class FrmCalculator : Form
    {
        // 8. declare the variable for the CalculatorClass named cal
        CalculatorClass cal;


        public FrmCalculator()
        {
            InitializeComponent();

            cal = new CalculatorClass();

        }

        // 9. two (2) variables where the data types are double with a variable named num1 and num2
        double num1;
        double num2;

        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_Calculate_Click(object sender, EventArgs e)
        {
            // 10 - 11. Get the value of num1 and num2
            num1 = Convert.ToDouble(tBx_Input1.Text);
            num2 = Convert.ToDouble(tBx_Input2.Text);

            double result = 0;



            //12-14
            switch (cBx_Operator.SelectedItem.ToString())
            {

                case "+":
                    cal.CalculateEvent += new Formula<double>(cal.GetSum);
                    lbl_DisplayTotal.Text = cal.GetSum(num1, num2).ToString();
                    cal.CalculateEvent -= new Formula<double>(cal.GetSum);
                    break;

                case "-":
                    cal.CalculateEvent += new Formula<double>(cal.GetDifference);
                    lbl_DisplayTotal.Text = cal.GetDifference(num1, num2).ToString();
                    cal.CalculateEvent -= new Formula<double>(cal.GetDifference);
                    break;

                case "*":
                    cal.CalculateEvent += new Formula<double>(cal.GetProduct);
                    lbl_DisplayTotal.Text = cal.GetProduct(num1, num2).ToString();
                    cal.CalculateEvent -= new Formula<double>(cal.GetProduct);
                    break;

                case "/":
                    cal.CalculateEvent += new Formula<double>(cal.GetQuotient);
                    lbl_DisplayTotal.Text = cal.GetQuotient(num1, num2).ToString();
                    cal.CalculateEvent -= new Formula<double>(cal.GetQuotient);
                    break;
            }


            }


        
    }
}
