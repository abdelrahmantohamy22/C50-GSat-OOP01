using System.Collections;
using System.Drawing;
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
            // of its data (City and Street) on the stack.Modifying the copy changes only the new variable, leaving the original DeliveryAddress variable untouched.
            //Because Customer is a class (a reference type in C#), 
            //copying a Customer variable into another variable copies the
            //reference rather than duplicating the object itself. Both variables point to the same object on the heap, so
            //modifying the object through either variable is visible through the other.

            #endregion


        }
    }
}
