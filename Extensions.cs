using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Linq
{
    internal static class Extensions
    {

        public static int Reverse(this int number)
        {
            int Reversed = 0, Remainder;
            while(number!=0)
            {
                Remainder = number % 10;
                Reversed=Reversed*10+ Remainder;
                number = number / 10;
            }

            return Reversed;
        }
    }
}
