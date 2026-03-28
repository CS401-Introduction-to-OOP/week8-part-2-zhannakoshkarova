// See https://aka.ms/new-console-template for more information

using week_8_pt2;
//task 1
var file = new FileResource("report.txt");
var network = new NetworkResource("api.company.local");
var manager = new ResourceManager<Resource>();

manager.AddResource(file);
manager.AddResource(network);

manager.OpenAll();

Console.WriteLine(file.IsOpen);

manager.CloseAll();

Console.WriteLine(network.IsOpen);

//task 2

Point p1 = new Point { X = 1, Y = 2 };
Point p2 = p1;
p2.X = 3;
p2.Y = 12345;
p1.Print();
p2.Print();
Console.WriteLine();

PointRef r1 = new PointRef { X = 1, Y = 2 };
PointRef r2 = r1;
r2.X = 34;
r2.Y = 6789;
r1.Print();
r2.Print();
Console.WriteLine();

BoxingTester.Test();
