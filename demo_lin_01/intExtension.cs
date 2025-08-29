using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo_lin_01
{
    internal static class IntExtension
    {
        // extnestion method => class must be static and non-generic
        // // logic 

        public static int Reverse(this int Number) // 12345
        {
            int reversedNumber = 0;
            int reminder;

            while (Number != 0) // 12345 | 1234 | 123 | 12 | 1 | 0
            {
                reminder = Number % 10;
                // 12345 % 10 = 1234.5 = 5
                // 1234 % 10 = 123.4 = 4
                // 123 % 10 = 12.3 = 3
                // 12 % 10 = 1.2 = 2
                // 1 % 10 = 0.1 = 1
                reversedNumber = reversedNumber * 10 + reminder;
                // 0 * 10 + 5 = 5
                // 5 * 10 + 4 = 54
                // 54 * 10 + 3 = 543
                // 543 * 10 + 2 = 5432
                // 5432 * 10 + 1 = 54321
                Number = Number / 10;
                // 12345 / 10 = 1234
                // 1234 / 10 = 123
                // 123 / 10 = 12
                // 12 / 10 = 1
                // 1 / 10 = 0
            }
            return reversedNumber;
        }
    }
}
