using System.Collections;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP01
{
    internal class Program
    {

        #region  Create a DeliveryAddress struct with:
        public struct DeliveryAddress
        {
           public string city;
           public string street;
            public int buildingNumber;
            public DeliveryAddress(string city, string street, int buildingNumber)
            {
               this.city = city;
                this.street = street;
                this.buildingNumber = buildingNumber;
            }
            public string GetFullAddress()
            {
                return $"{city}, {street} ,{buildingNumber}";
            }

        }
        #endregion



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

            #region Question 2
            // a-No validation: External code can set invalid values like negative Weight or negative DeliveryFee, or an empty Description.
            // Uncontrolled modification: Anyone can directly overwrite fields at any time with no access rules.
            // Poor maintainability: Other code depends directly on internal fields, making future changes(like calculating DeliveryFee automatically) harder without breaking callers.
            // b-Data validation: We can check values inside the set accessor and reject invalid ones(such as <= 0 for weight or fee).
            //Controlled access: We can restrict writing(e.g., read-only or private set) so values aren't changed arbitrarily.
            //Better encapsulation &flexibility: Internal representation can change(such as computing DeliveryFee from Weight) without changing how external code uses Shipment.
            #endregion

            #region Smart Delivery Management System

            DeliveryAddress deliveryAddress01 = new DeliveryAddress("cairo","shoubra",123);
            DeliveryAddress deliveryAddress02 = deliveryAddress01;
            deliveryAddress02.city = "alex";
            deliveryAddress02.street = "elagamy";
            deliveryAddress02.buildingNumber = 456;
            Console.WriteLine("Original: " + deliveryAddress01.GetFullAddress());
            Console.WriteLine("Copy: " + deliveryAddress02.GetFullAddress());



            #endregion


        }
    }
}
