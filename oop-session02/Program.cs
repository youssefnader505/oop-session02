using oop_session02;

DeliveryCenter center = new DeliveryCenter();

Console.Write("Center Name: ");
center.CenterName = Console.ReadLine();
//معنيديش افكار اسامي متغيرات تاني بح كده

//Standard Shipment
Console.WriteLine("\n--- Standard Shipment ---");
Console.Write("Tracking Code: "); string tc1 = Console.ReadLine();
Console.Write("Description: "); string d1 = Console.ReadLine();
Console.Write("Weight: "); decimal w1 = decimal.Parse(Console.ReadLine());
Console.Write("DeliveryFee: "); decimal f1 = decimal.Parse(Console.ReadLine());
Console.Write("City: "); string c1 = Console.ReadLine();
Console.Write("Street: "); string s1 = Console.ReadLine();
Console.Write("BuildingNumber: "); int b1 = int.Parse(Console.ReadLine());

DeliveryAddress addr1 = new DeliveryAddress(c1, s1, b1);
StandardShipment std = new StandardShipment(tc1, d1, w1, f1, addr1);
center.AddShipment(std);

//expresssssssssssssssssssssssssssssssssssssssssssssssssss
Console.WriteLine("--- Express Shipment ---");
Console.Write("Tracking Code: "); string tc2 = Console.ReadLine();
Console.Write("Description: "); string d2 = Console.ReadLine();
Console.Write("Weight: "); decimal w2 = decimal.Parse(Console.ReadLine());
Console.Write("DeliveryFee: "); decimal f2 = decimal.Parse(Console.ReadLine());
Console.Write("City: "); string c2 = Console.ReadLine();
Console.Write("Street: "); string s2 = Console.ReadLine();
Console.Write("BuildingNumber: "); int b2 = int.Parse(Console.ReadLine());
Console.Write("ExtraFee: "); decimal e2 = decimal.Parse(Console.ReadLine());

DeliveryAddress addr2 = new DeliveryAddress(c2, s2, b2);
ExpressShipment exp = new ExpressShipment(tc2, d2, w2, f2, addr2, e2);
center.AddShipment(exp);

//  international Shipment 
Console.WriteLine("\n--- International Shipment ---");
Console.Write("Tracking Code: "); string tc3 = Console.ReadLine();
Console.Write("Description: "); string d3 = Console.ReadLine();
Console.Write("Weight: "); decimal w3 = decimal.Parse(Console.ReadLine());
Console.Write("DeliveryFee: "); decimal f3 = decimal.Parse(Console.ReadLine());
Console.Write("City: "); string c3 = Console.ReadLine();
Console.Write("Street: "); string s3 = Console.ReadLine();
int b3;
while (true)
{
    Console.Write("BuildingNumber: ");
    string buildingNumberInput = Console.ReadLine();
    if (int.TryParse(buildingNumberInput, out b3))
        break;

    if (buildingNumberInput == null)
        throw new InvalidOperationException("Input ended before a building number was entered.");

    Console.WriteLine("Please enter a valid integer.");
}
Console.Write("DestinationCountry: "); string dc3 = Console.ReadLine();
Console.Write("CustomsFee: "); decimal cf = decimal.Parse(Console.ReadLine());

DeliveryAddress addr3 = new DeliveryAddress(c3, s3, b3);
InternationalShipment intl = new InternationalShipment(tc3, d3, w3, f3, addr3, dc3, cf);
center.AddShipment(intl);

// prrint all 
Console.WriteLine("\n--- All Shipments ---");
center.PrintAllShipments();

// Search 
Console.Write("Enter tracking code to search: ");
Shipment found = center[Console.ReadLine()];
if (found != null)
{
    Console.WriteLine("Shipment found:");
    found.PrintShipment();
}
else
{
    Console.WriteLine("Shipment not found.");
}

// Remove
Console.Write("\nEnter tracking code to remove: ");
if (center.RemoveShipment(Console.ReadLine()))
    Console.WriteLine("Shipment removed.");
else
    Console.WriteLine("Shipment not found.");

// Print remaining 
Console.WriteLine("\n--- Remaining Shipments ---");
center.PrintAllShipments();
//there is an error but i give up </3
//kefaya l7d keda