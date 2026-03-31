using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace DataTypesPart1
{
    public class FinanceCalculator
    {
        public string CalculatePercentDeposit(decimal initialDeposit, int years, decimal interestRate)
        {
            var result = new StringBuilder();
            var sum = initialDeposit;
            var depositCoefficient = 1m + interestRate / 100m;

            for (var i = 1; i <= years; i++)
            {
                sum *= depositCoefficient;
                result.AppendLine($"Год {i}: {sum:F2} руб.");
            }

            return result.ToString();
        }

        
    }

    public class Program
    {
        public static void Main()
        {
            var calculator = new FinanceCalculator();
            var result = calculator.CalculatePercentDeposit(1000m, 3, 10m);

            Console.WriteLine(result);
        }
    }

}
