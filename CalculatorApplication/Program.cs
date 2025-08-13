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
        private event Formula<double> calculateEvent;
        public event Formula<double> CalculateEvent
        {
            add
            {
                Console.WriteLine("Added the Delegate");
                calculateEvent += value;
            }
            remove
            {
                Console.WriteLine("Removed the Delegate");
                calculateEvent += value;
            }
        }

        // 6. methods for sum and diff
        public int GetSum(int arg1, int arg2)
        {
            return arg1 + arg2;
        }

        public int GetDifference(int arg1, int arg2)
        {
            return arg1 - arg2;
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
