using System;
using System.Collections.Generic;
using AutoServiceApp.Models;

namespace AutoServiceApp
{
    public class ServiceOrder
    {
        public Customer Customer { get; set; }
        public Vehicle Vehicle { get; set; }
        public string RepairType { get; set; }
        public string Status { get; set; }
        public decimal TotalCost => Vehicle.GetServiceCost();

        // Подія зміни статусу замовлення (Lab08)
        public event EventHandler<OrderStatusChangedEventArgs>? StatusChanged;

        private readonly List<string> _operations = new();

        public ServiceOrder(
            Customer customer,
            Vehicle vehicle,
            string repairType = "Планове ТО",
            string status = "В роботі")
        {
            Customer = customer;
            Vehicle = vehicle;
            RepairType = repairType;
            Status = status;
        }

        public void AddOperation(string operationName)
        {
            _operations.Add(operationName);
        }

        // Метод для зміни статусу з викликом події (Lab08)
        public void ChangeStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus) || Status == newStatus)
                return;

            string oldStatus = Status;
            Status = newStatus;

            StatusChanged?.Invoke(
                this,
                new OrderStatusChangedEventArgs($"{Vehicle.Brand} {Vehicle.Model}", oldStatus, newStatus)
            );
        }

        // Створення незмінного зведення замовлення (Lab09)
        public WorkOrderSnapshot ToSnapshot(
            string orderNumber = "ORD-2026-001",
            string vin = "WVWZZZ1KZ6W123456",
            int mileageKm = 120000,
            DateTime? completedAt = null,
            string? vehicleNote = null)
        {
            string normalizedStatus = Status switch
            {
                "Завершено" or "Completed" => "Completed",
                "Скасовано" or "Cancelled" => "Cancelled",
                _ => "InProgress"
            };

            return new WorkOrderSnapshot(
                OrderNumber: orderNumber,
                Vin: vin,
                Status: normalizedStatus,
                Cost: new RepairCost(TotalCost),
                VehicleMileage: new Mileage(mileageKm),
                CompletedAt: completedAt,
                VehicleNote: vehicleNote
            );
        }

        public void DisplayOrderInfo()
        {
            Console.WriteLine("\n=== ЗАМОВЛЕННЯ-НАРЯД (КОМПОЗИЦІЯ) ===");
            Console.WriteLine($"Клієнт: {Customer.Name} (Тел: {Customer.Phone})");
            Console.WriteLine($"Транспортний засіб: {Vehicle.Brand} {Vehicle.Model}");
            Console.WriteLine($"Тип ремонту: {RepairType} | Статус: {Status}");
            Console.WriteLine("Перелік робіт:");
            foreach (var op in _operations)
            {
                Console.WriteLine($"  - {op}");
            }
            Console.WriteLine($"Загальна вартість: {TotalCost} грн");
        }
    }
}