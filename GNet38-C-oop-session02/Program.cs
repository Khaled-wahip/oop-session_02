using GNet38_C_oop_session02.Inheritance;
using GNet38_C_oop_session02.struct1;

namespace GNet38_C_oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 : Theoretical Questions
            #region Question1
            /*a) What is the difference between a class and a struct?
 * class  //reference type,Stored in Heap,Copies the reference ,Supported inheritance,Can be Null and Best for Complex data with behavior.
 Struct //Value Type,Stored in stack,Copies Value ,Not Supported inheritance,Cannot be null and Best for Small,Simple data,better performance.
b) Why are classes more suitable than structs for large applications?
//Because Class Best for Complex data with behavior.
*/
            #endregion
            #region Question2
            //a) Which class is the parent class?   (Shipment)
            //b) Which class is the child class?  (ExpressShipment)
            //c) What members are inherited by ExpressShipment?  (TrackingCode)
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //(Inheritance is better because it allows code reusability, reduces code duplication.)


            #endregion
            //Part 02 : Practical Questions
            #region Question3

            //DeliveryAddress deliveryAddress = new DeliveryAddress("khaled", "Main Street", 123);
            //Console.WriteLine(deliveryAddress);
            //DeliveryAddress delivery = new DeliveryAddress();
            //delivery = deliveryAddress;
            //delivery.BuildingNumber = 456;
            //delivery.City = "Ahmed";
            //delivery.Street = "Second Street";
            //Console.WriteLine(deliveryAddress);
            //Console.WriteLine(delivery);
            ////2
          
            //InternationalShipment internationalShipment = new InternationalShipment("SD003","laptop", 5.0m, 100.0m, new DeliveryAddress("John Doe", "123 Main Street", 456), "Egypt", 50.0m, 150.0m);
            // StandardShipment standardShipment = new StandardShipment("SD001", "Books", 2.5m, 50.0m, new DeliveryAddress("Jane Smith", "456 Elm Street", 789));
          
            //ExpressShipment expressShipment = new ExpressShipment("SD002", "Clothes", 1.2m, 75.0m, new DeliveryAddress("Alice Johnson", "789 Oak Avenue", 321), 25.0m, 100.0m); 
            
            //Console.WriteLine("Standard Shipment");
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine(standardShipment);
            //Console.WriteLine("==============================================================================");
            //Console.WriteLine("Express Shipment");
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine(expressShipment);
            //Console.WriteLine("==============================================================================");
            //Console.WriteLine("international ShipmentI"); Console.WriteLine(); Console.WriteLine(); Console.WriteLine();
            //Console.WriteLine(internationalShipment);
            
            #endregion


        }
    }
}
