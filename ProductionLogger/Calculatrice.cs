using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionLogger
{
    public class Calculatrice
    {
        int MaxLimit = 1000;
        private const int MaxSubtractionLimit = 500; 

        public int Add(int x, int y)
        {
            if (x < 0 || y < 0)
            {
                throw new ArgumentException("Negative numbers are not allowed");
            }
            if (x + y > MaxLimit)
            {
                throw new OverflowException($"Sum exceeds the maximum allowed limit of {MaxLimit}");
            }
            return x + y;
        }

        public int Subtract(int x, int y)
        {
            int result= x - y;
            if (result < 0)
            {
                throw new InvalidOperationException("Result of subtraction cannot be negative");
            }

            if (result > MaxSubtractionLimit)
            {
                throw new OverflowException($"Subtraction result exceeds the maximum limit of {MaxSubtractionLimit}");
            }

            return result;
        }

        public int Multiply(int x, int y)
        {
            return x * y;
        }

        public double Divide(int x, int y)
        {
            if (y == 0)
                throw new DivideByZeroException("Impossible de diviser par zéro !");
            return (double)x / y;
        }
    }
}
