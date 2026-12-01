using System.Drawing;

namespace AssigmentOOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Q1
            ////struct 
            ////كل متغير بيكون ليه نسخه مستقله من البيانات
            //DeliveryAddress d1 = new DeliveryAddress();
            //d1.City = "Minya";
            //d1.Street = "Taha Hassen";
            //DeliveryAddress d2 = d1;
            //d2.City = "Alex";
            //Console.WriteLine($"Delivery in city:{d1.City},street:{d1.Street}");
            //Console.WriteLine($"Delivery in city:{d2.City},street:{d2.Street}");
            ////class
            //// هما الاتنين بيشاور علي نفس المكان في heep عشان كدا التغير سمع في الاتنين
            //Customer c1 = new Customer();
            //c1.Name = "Sara";
            //Customer c2 = c1;
            //c2.Name = "Alaa";
            //Console.WriteLine($"customer name:{c1.Name}");
            //Console.WriteLine($"customer name:{c2.Name}");
            #endregion

            #region Q2
            //-----------A---------
            /*1-no data protection : اي حد يقدر يغير القيم
              2-no validation:مفيش تحقق من صحه القيم
              3-poor encapsulation:مفيش تحكم فيها او تعديل فيها
             */
            //---------B-------------
            /*
             * 1-add access modify Private 
             * 2-use properties
             * 3-add validation
             */
            #endregion

            #region Part 02 Q1
            //DeliveryAddress d1 = new DeliveryAddress("Cairo", "nasser", 9);
            //DeliveryAddress d2 = d1;
            //d2.City = "Alex";
            //Console.WriteLine(d1.GetFullAddress());
            //Console.WriteLine(d2.GetFullAddress());
            #endregion
            #region part02 Q6
            DeliveryCenter center = new DeliveryCenter();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, building);

                Shipment shipment =
                    new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
            }
            // e) Ask for tracking code
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            // g) Print shipment if found
            if(center.SearchTrackingCode(searchCode))
            {
                Console.WriteLine("Shipment found:");
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }


            // h) Demonstrate struct copy behavior
            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original =
                new DeliveryAddress("Minya", "Taha Hassen", 15);

            DeliveryAddress copied = original;

            copied = new DeliveryAddress(
                "Minya", "Hapashy", 20);

            Console.WriteLine("Original Address: "
                + original.GetFullAddress());

            Console.WriteLine("Copied Address: "
                + copied.GetFullAddress());
            #endregion
        }
    }
}
