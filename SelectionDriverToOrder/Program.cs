using BenchmarkDotNet.Running;
using SelectionDriverToOrder.Models;
using SelectionDriverToOrder.Service;
using System.Threading.Channels;

public class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<DriverService>();

        var service = new DriverService();

        PrintResult(service.QuickSortSearch());

        PrintResult(service.FindNearestPriorityQueue());

        PrintResult(service.BubbleSortSearch());
    }

    public static void PrintResult(List<Driver> result)
    {
        Console.WriteLine("5 ближайших водителей:");
        foreach (var i in result)
        {
            Console.WriteLine("id водителя: " + i.Id);
        }
    }
}