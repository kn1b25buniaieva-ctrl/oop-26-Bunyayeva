using System;
using System.Collections.Generic;
using System.Linq;
using AutoServiceApp.Models;

namespace AutoServiceApp
{
    public record OrderProjection(string ClientName, string VehicleInfo, string RepairType, string Status, decimal Cost);
    public record RepairTypeSummary(string RepairType, int OrdersCount, decimal TotalCost);

    public class ServiceStationManager
    {
        public Repository<ServiceOrder> OrderRepository { get; } = new();
        private readonly Dictionary<string, Car> _carsByPlate = new(StringComparer.OrdinalIgnoreCase);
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

        public IEnumerable<ServiceOrder> GetQueuedOrders()
        {
            foreach (var order in _serviceQueue)
            {
                yield return order;
            }
        }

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

        public IEnumerable<ServiceOrder> FilterOrdersByStatusSorted(string status)
        {
            return OrderRepository.GetAll()
                .Where(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(o => o.TotalCost);
        }

        public IEnumerable<ServiceOrder> FilterOrdersByRepairTypeQuerySyntax(string repairType)
        {
            var query =
                from o in OrderRepository.GetAll()
                where o.RepairType.Equals(repairType, StringComparison.OrdinalIgnoreCase)
                orderby o.TotalCost ascending
                select o;

            return query;
        }

        public IEnumerable<OrderProjection> GetOrdersProjection()
        {
            return OrderRepository.GetAll()
                .Select(o => new OrderProjection(
                    o.Customer.Name,
                    $"{o.Vehicle.Brand} {o.Vehicle.Model} ({o.Vehicle.Year})",
                    o.RepairType,
                    o.Status,
                    o.TotalCost
                ));
        }

        public IEnumerable<RepairTypeSummary> GetRepairTypeStatistics()
        {
            return OrderRepository.GetAll()
                .GroupBy(o => o.RepairType)
                .Select(g => new RepairTypeSummary(
                    g.Key,
                    g.Count(),
                    g.Sum(o => o.TotalCost)
                ))
                .OrderByDescending(s => s.TotalCost);
        }
    }
}