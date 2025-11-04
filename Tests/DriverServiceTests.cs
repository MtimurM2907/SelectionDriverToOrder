using NUnit.Framework;
using SelectionDriverToOrder.Models;
using SelectionDriverToOrder.Service;

namespace Tests
{
    [TestFixture]
    public class DriverServiceTests
    {
        private List<Driver> _drivers;
        private Order _order;

        [SetUp]
        public void Setup()
        {
            _order = new Order(0, 0);
            _drivers = new List<Driver>
            {
                new Driver(1, 1, 1),
                new Driver(2, 2, 2),
                new Driver(3, 3, 3),
                new Driver(4, 4, 4),
                new Driver(5, 5, 5),
                new Driver(6, 10, 10),
                new Driver(7, 8, 8),
                new Driver(8, 6, 6)
            };
        }

        [Test]
        public void QuickSortSearch_ShouldReturnCorrectDrivers()
        {
            var service = new DriverService(_drivers, _order, 3);

            var result = service.QuickSortSearch();

            Assert.Multiple(() =>
            {
                Assert.That(result, Has.Count.EqualTo(3));
                Assert.That(result[0].Id, Is.EqualTo(1));
                Assert.That(result[1].Id, Is.EqualTo(2));
                Assert.That(result[2].Id, Is.EqualTo(3));
            });
        }

        [Test]
        public void FindNearestPriorityQueue_ShouldReturnCorrectDrivers()
        {
            var service = new DriverService(_drivers, _order, 3);

            var result = service.FindNearestPriorityQueue();

            Assert.Multiple(() =>
            {
                Assert.That(result, Has.Count.EqualTo(3));
                Assert.That(result[0].Id, Is.EqualTo(1));
                Assert.That(result[1].Id, Is.EqualTo(2));
                Assert.That(result[2].Id, Is.EqualTo(3));
            });
        }

        [Test]
        public void BubbleSortSearch_ShouldReturnCorrectDrivers()
        {
            var service = new DriverService(_drivers, _order, 3);

            var result = service.BubbleSortSearch();

            Assert.Multiple(() =>
            {
                Assert.That(result, Has.Count.EqualTo(3));
                Assert.That(result[0].Id, Is.EqualTo(1));
                Assert.That(result[1].Id, Is.EqualTo(2));
                Assert.That(result[2].Id, Is.EqualTo(3));
            });
        }

        [Test]
        public void AllAlgorithms_ShouldReturnSameResults()
        {
            var service = new DriverService(_drivers, _order, 4);

            var result1 = service.QuickSortSearch();
            var result2 = service.FindNearestPriorityQueue();
            var result3 = service.BubbleSortSearch();

            var ids1 = result1.Select(d => d.Id).ToList();
            var ids2 = result2.Select(d => d.Id).ToList();
            var ids3 = result3.Select(d => d.Id).ToList();

            Assert.That(ids2, Is.EquivalentTo(ids1));
            Assert.That(ids3, Is.EquivalentTo(ids1));
        }

        [Test]
        public void Search_WithEmptyList_ShouldReturnEmpty()
        {
            var service = new DriverService(new List<Driver>(), _order, 5);

            Assert.Multiple(() =>
            {
                Assert.That(service.QuickSortSearch(), Is.Empty);
                Assert.That(service.FindNearestPriorityQueue(), Is.Empty);
                Assert.That(service.BubbleSortSearch(), Is.Empty);
            });
        }

        [Test]
        public void Search_WithSingleDriver_ShouldReturnThatDriver()
        {
            var singleDriver = new List<Driver> { new Driver(99, 10, 10) };
            var service = new DriverService(singleDriver, _order, 5);

            var result = service.QuickSortSearch();

            Assert.Multiple(() =>
            {
                Assert.That(result, Has.Count.EqualTo(1));
                Assert.That(result[0].Id, Is.EqualTo(99));
            });
        }

        [Test]
        public void Search_WithZeroCount_ShouldReturnEmpty()
        {
            var service = new DriverService(_drivers, _order, 0);

            Assert.Multiple(() =>
            {
                Assert.That(service.QuickSortSearch(), Is.Empty);
                Assert.That(service.FindNearestPriorityQueue(), Is.Empty);
                Assert.That(service.BubbleSortSearch(), Is.Empty);
            });
        }

        [Test]
        public void Search_WithDifferentOrderPosition_ShouldWork()
        {
            var order = new Order(5, 5);
            var service = new DriverService(_drivers, order, 2);

            var result = service.QuickSortSearch();

            Assert.That(result, Has.Count.EqualTo(2));
        }

        [Test]
        public void Search_WithExactDriverCount_ShouldReturnAll()
        {
            var service = new DriverService(_drivers, _order, 8);

            var result = service.QuickSortSearch();

            Assert.That(result, Has.Count.EqualTo(8));
        }
    }
}
