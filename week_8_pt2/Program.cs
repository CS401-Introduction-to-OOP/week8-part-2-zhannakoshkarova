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

//task 3
var container = new DataContainer<DataItem>();
for (int i = 0; i < 10000; i++)
{
    var item = new DataItem
    {
        Id = $"item-{i}"
        ,
        Payload = new byte[1024]
    };
    container.AddItem(item);
}
Console.WriteLine($"Total size before GC: {container.GetTotalSize()} bytes");
GC.Collect();
Console.WriteLine("GC.Collect() was called.");
Console.WriteLine($"Total size after GC: {container.GetTotalSize()} bytes");