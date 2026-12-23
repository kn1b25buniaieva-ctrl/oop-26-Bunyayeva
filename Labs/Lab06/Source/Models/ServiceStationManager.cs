using System;
using System.Collections.Generic;
using AutoServiceApp.Models;

namespace AutoServiceApp
{
    public class ServiceStationManager
    {
        // 1. Generic-репозиторій для замовлень на ремонт
        public Repository<ServiceOrder> OrderRepository { get; } = new();

        // 2. Dictionary<string, Car> для доступу до авто за державним номером
        private readonly Dictionary<string, Car> _carsByPlate = new(StringComparer.OrdinalIgnoreCase);

        // 3. Queue<ServiceOrder> для черги обслуговування (FIFO)
        private readonly Queue<ServiceOrder> _serviceQueue = new();

        public int QueueCount => _serviceQueue.Count;

        public void RegisterCar(string licensePlate, Car car)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
                throw new ArgumentException("Державний номер не може бути порожнім.");

            _carsByPlate[licensePlate] = car ?? throw new ArgumentNullException(nameof(car));
        }

        public Car? FindCarByPlate(string licensePlate)
        {
            _carsByPlate.TryGetValue(licensePlate, out var car);
            return car;
        }

        public void EnqueueOrder(ServiceOrder order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            OrderRepository.Add(order);
            _serviceQueue.Enqueue(order);
        }

        public ServiceOrder? ProcessNextOrder()
        {
            if (_serviceQueue.Count == 0)
                return null;

            return _serviceQueue.Dequeue();
        }

        // Ітератор черги замовлень з використанням IEnumerable<ServiceOrder> та yield return
        public IEnumerable<ServiceOrder> GetQueuedOrders()
        {
            foreach (var order in _serviceQueue)
            {
                yield return order;
            }
        }

        // Ітератор замовлень конкретного клієнта з yield return
        public IEnumerable<ServiceOrder> GetOrdersByCustomer(string customerName)
        {
            foreach (var order in OrderRepository.GetAll())
            {
                if (order.Customer.Name.Equals(customerName, StringComparison.OrdinalIgnoreCase))
                {
                    yield return order;
                }
            }
        }
    }
}