using System.Collections;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Because DeliveryAddress is a struct (a value type in C#), 
            //copying it into another variable creates an independent copy
            //    of its data (City and Street) on the stack.Modifying the copy changes only the new variable, leaving the original DeliveryAddress variable untouched.
            #endregion
        }
    }
}
