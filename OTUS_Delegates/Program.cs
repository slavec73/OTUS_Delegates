// See https://aka.ms/new-console-template for more information
using OTUS_Delegates;
using OTUS_Delegates.Extensions;
using OTUS_Delegates.FileSearch;

Console.WriteLine("Hello, World!");
var products = new List<Product>
{
    new Product { Name="Phone", Price=500 },
    new Product { Name="Laptop", Price=1500 },
    new Product { Name="Mouse", Price=50 }
};
var max = products.GetMax(x => x.Price);


Console.WriteLine($"Максимальный товар: {max.Name} {max.Price}");


var searcher = new FileSearcher();


searcher.FileFound += (sender, args) =>
{
    Console.WriteLine($"Найден файл: {args.FileName}");


    if (args.FileName.Contains("stop"))
    {
        Console.WriteLine("Поиск остановлен");

        searcher.Stop();
    }
};


searcher.Search(@"C:\Temp");

Console.ReadLine();
