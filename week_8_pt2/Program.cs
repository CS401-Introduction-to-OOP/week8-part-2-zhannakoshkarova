// See https://aka.ms/new-console-template for more information

using week_8_pt2;

var file = new FileResource("report.txt");
var network = new NetworkResource("api.company.local");
var manager = new ResourceManager<Resource>();

manager.AddResource(file);
manager.AddResource(network);

manager.OpenAll();

Console.WriteLine(file.IsOpen);

manager.CloseAll();

Console.WriteLine(network.IsOpen);