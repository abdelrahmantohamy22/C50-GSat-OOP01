using System.Collections;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using static C50_GSat_OOP01.Program;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP01
{
    internal class Program
    {

        #region  Create a DeliveryAddress struct with:
        public struct DeliveryAddress
        {
           public string? city;
            public string? street;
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

        #region 2.Ceate a Shipment struct
        public struct Shipment
        {
            private string? TrackingCode;
            private string? Description;
            private double Weight  ;
            private decimal DeliveryFee ;
            public DeliveryAddress Destination;

            public string getTrackingCode()
            {
                return TrackingCode;
            }
            public string getDescription()
            {
                return Description;
            }
            public double getWeight()
            {
                return Weight;
            }
            public decimal getDeliveryFee()
            {
                return DeliveryFee;
            }

            private string setTrackingCode(string trackingCode)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    Console.WriteLine ("Tracking code cannot be empty.");
                }
                TrackingCode = trackingCode;
                return TrackingCode;
            }
            public string setDescription(string Description)
            {
                if (string.IsNullOrWhiteSpace(Description))
                {
                    Console.WriteLine("Tracking code cannot be empty.");
                }
                TrackingCode = Description;
                return Description;
            }
            public double setWeight(double Weight)
            {
                if (Weight == 0)
                {
                    Console.WriteLine("Weight must be greater than zero.");
                }
                this.Weight = Weight;
                return Weight;
            }
            private decimal setDeliveryFee(decimal DeliveryFee)
            {
                if (DeliveryFee == 0)
                {
                    Console.WriteLine("Delivery fee must be greater than zero.");
                }
                this.DeliveryFee = DeliveryFee;
                return DeliveryFee;
            }
            public decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + ((decimal)Weight * 5m);
                }
            }
           public Shipment(string TrackingCode)
            {
                this.TrackingCode = TrackingCode;
               
            }
            public Shipment(string Description,double Weight, decimal DeliveryFee, DeliveryAddress Destination)
            {
               this.Description = "Unknown";
               this.Weight = 1;
               this.DeliveryFee = 50;
               this.Destination = default;
            }
            public Shipment(string TrackingCode, string Description, double Weight, decimal DeliveryFee, DeliveryAddress Destination)
            {
                this.TrackingCode = TrackingCode;
                this.Description = "Unknown";
                this.Weight = 1;
                this.DeliveryFee = 50;
                this.Destination = default;
               
            }
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee <= 0)
                {
                    Console.WriteLine("Delivery fee must be greater than zero.");
                    return;
                }
                DeliveryFee = newFee;
            }
            public void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight} kg");
                Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            }
        }
        public struct DeliveryCenter
        {
            private Shipment[] shipments;
            private int count;

            public DeliveryCenter()
            {
                shipments = new Shipment[10];
                count = 0;
            }

            public Shipment this[int index]
            {
                get
                {
                    if (shipments != null && index >= 0 && index < count)
                    {
                        return shipments[index];
                    }
                    return default;
                }
                set
                {
                    if (shipments != null && index >= 0 && index < count)
                    {
                        shipments[index] = value;
                    }
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    if (shipments != null && trackingCode != null)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (shipments[i].getTrackingCode() == trackingCode)
                            {
                                return shipments[i];
                            }
                        }
                    }
                    return default;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipments == null)
                {
                    shipments = new Shipment[10];
                    count = 0;
                }

                if (count >= 10)
                {
                    return false;
                }

                shipments[count] = shipment;
                count++;
                return true;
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
            #region 6. In Main, build a Console Application that does the following:
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            for (int i = 0; i < 3; i++)
                Console.WriteLine($"\n--- Enter data for Shipment #{i + 1} ---");
            Console.WriteLine("Tracking Code");
            string trackingCode = Console.ReadLine() ?? "";
            Console.WriteLine("description");
            string description = Console.ReadLine();
            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine());
            Console.WriteLine("DeliveryFee");
            decimal deliveryFee = decimal.Parse(Console.ReadLine());
            Console.WriteLine(" City");
            string city = Console.ReadLine() ?? "";
            Console.WriteLine(" Street");
            string street = Console.ReadLine() ?? "";
            Console.WriteLine(" Building Number");
            int buildingNumber = int.Parse(Console.ReadLine());
            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            Shipment shipmentt = new Shipment(trackingCode, description, weight, deliveryFee, deliveryAddress);
            bool added = deliveryCenter.AddShipment(shipmentt);
            Console.WriteLine(added ? "Shipment added successfully." : "Delivery center is full.");
            Console.WriteLine("\n--- Printing Shipments Using Integer Indexer ---");
            for (int i = 0; i < 3; i++)
            {
                deliveryCenter[i].PrintShipment();
                Console.WriteLine("-----------------------------");
            }
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment found = deliveryCenter[searchCode];

            if (!string.IsNullOrEmpty(found.getTrackingCode()))
            {
                Console.WriteLine("\n--- Shipment Found ---");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }
            Console.WriteLine("\n--- Demonstrating DeliveryAddress Struct Copy Behavior ---");
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir St", 10);
            DeliveryAddress address2 = address1;
            address2.city = "Alexandria";
            address2.buildingNumber = 25;
            Console.WriteLine("Original: " + address1.GetFullAddress());
            Console.WriteLine("Copy: " + address2.GetFullAddress());
            #endregion


        }
    }
}
