using BenchmarkDotNet.Attributes;
using SelectionDriverToOrder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionDriverToOrder.Service
{
    [MemoryDiagnoser]
    [SimpleJob]
    public class DriverService
    {
        public List<Driver> drivers = new List<Driver>();
        public Order order;
        public int count;

        //создание водителей, заказа и задается количество ближайших водителей
        public DriverService()
        {
            var random = new Random();
            for (int i = 0; i < 30; i++)
            {
                drivers.Add(new Driver(i, random.Next(0, 100), random.Next(0, 100)));
            }
            order = new Order(15, 25);
            count = 5;
        }

        public DriverService(List<Driver> drivers, Order order, int count = 5)
        {
            this.drivers = drivers;
            this.order = order;
            this.count = count;
        }

        //Алгоритм 1: сортировка всех водителей по возрастанию расстояния методом быстрой сортировки
        [Benchmark]
        public List<Driver> QuickSortSearch()
        {
            var result = drivers
                .Select(d => new { driver = d, distance = CalculateDistance(d) })
                .OrderBy(d => d.distance)
                .Take(count)
                .Select(d => d.driver)
                .ToList();
            return result;
        }

        //Алгоритм 2: приоритетная очередь
        [Benchmark]
        public List<Driver> FindNearestPriorityQueue()
        {
            var queue = new PriorityQueue<Driver, double>();

            foreach (var driver in drivers)
            {
                var distance = CalculateDistance(driver);
                queue.Enqueue(driver, distance);
            }

            var result = new List<Driver>();
            for (int i = 0; i < count && queue.Count > 0; i++)
            {
                result.Add(queue.Dequeue());
            }

            return result;
        }

        //Алгоритм 3: сортировка пузырьковым алгоритмом
        [Benchmark]
        public List<Driver> BubbleSortSearch()
        {
            var driversWithDistance = drivers.Select(d => new { driver = d, distance = CalculateDistance(d) }).ToList();
            for (int i = 0; i < driversWithDistance.Count - 1; i++)
            {
                for (int j = 0; j < driversWithDistance.Count - i - 1; j++)
                {
                    if (driversWithDistance[j].distance > driversWithDistance[j + 1].distance)
                    {
                        var temp = driversWithDistance[j];
                        driversWithDistance[j] = driversWithDistance[j + 1];
                        driversWithDistance[j + 1] = temp;
                    }
                }
            }
            var result = driversWithDistance.Take(count).Select(d => d.driver).ToList();
            return result;
        }

        //Вычисление расстояния между заказом и водителем
        public double CalculateDistance(Driver driver)
        {
            return Math.Sqrt(Math.Pow(driver.X - order.X, 2) + Math.Pow(driver.Y - order.Y, 2));
        }
    }
}
