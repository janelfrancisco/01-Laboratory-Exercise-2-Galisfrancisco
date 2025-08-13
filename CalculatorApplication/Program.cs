using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculatorApplication
{
    // 4. class CalculatorClass created
    public delegate T Formula<T>(T arg1, T arg2);




    public class CalculatorClass
    {
        // 5. declare the generic delegate's variable
        public Formula<double> formula;


        // 7. event accessor named CalculateEvent with two (2) methods add and remove
        public event Formula<double> CalculateEvent
        {
            add
            {
                Console.WriteLine("Added the Delegate");
               
            }
            remove
            {
                Console.WriteLine("Removed the Delegate");
                
            }
        }

        // 6. methods for sum and diff
        public double GetSum(double arg1, double arg2)
        {
            return arg1 + arg2;
        }

        public double GetDifference(double arg1, double arg2)
        {
            return arg1 - arg2;
        }


        // 12. add two (2) return type methods named GetProduct for multiplication and GetQuotient for division
        public double GetProduct(double arg1, double arg2)
        {
            return arg1 * arg2;
        }
        public double GetQuotient(double arg1, double arg2)
        {
            return arg1 / arg2;
        }



        internal static class Program
        {



            /// <summary>
            /// The main entry point for the application.
            /// </summary>
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FrmCalculator());
            }
        }
    }
}
