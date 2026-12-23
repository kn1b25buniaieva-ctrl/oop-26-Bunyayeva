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