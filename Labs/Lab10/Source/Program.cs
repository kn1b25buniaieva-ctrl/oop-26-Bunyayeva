using System;
using System.Collections.Generic;
using System.Linq;
using AutoServiceApp.Models;

namespace AutoServiceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА №7: LINQ ТА ОБРОБКА КОЛЕКЦІЙ ОБ'ЄКТІВ ===\n");

            ServiceStationManager manager = new ServiceStationManager();

            Car car1 = new Car("Toyota", "Camry", 2021, 4);
            Car car2 = new Car("BMW", "X5", 2023, 5);
            Car car3 = new Car("Audi", "A6", 2020, 4);
            Car car4 = new Car("Honda", "Civic", 2019, 4);

            Customer customer1 = new Customer("Олександр Коваленко", "+380671112233");
            Customer customer2 = new Customer("Марія Шевченко", "+380509998877");
            Customer customer3 = new Customer("Ігор Бондаренко", "+380934445566");

            manager.RegisterCar("AA1234BB", car1);
            manager.RegisterCar("KA5678CI", car2);
            manager.RegisterCar("BC9012AK", car3);
            manager.RegisterCar("AI3456EE", car4);

            ServiceOrder order1 = new ServiceOrder(customer1, car1, "Планове ТО", "Завершено");
            order1.AddOperation("Заміна моторної оливи");
            order1.AddOperation("Діагностика ходової");

            ServiceOrder order2 = new ServiceOrder(customer2, car2, "Діагностика", "В роботі");
            order2.AddOperation("Комп'ютерна діагностика");

            ServiceOrder order3 = new ServiceOrder(customer1, car3, "Планове ТО", "В роботі");
            order3.AddOperation("Заміна гальмівних колодок");

            ServiceOrder order4 = new ServiceOrder(customer3, car4, "Ремонт двигуна", "В роботі");
            order4.AddOperation("Заміна ременя ГРМ");

            manager.EnqueueOrder(order1);
            manager.EnqueueOrder(order2);
            manager.EnqueueOrder(order3);
            manager.EnqueueOrder(order4);

            Console.WriteLine("--- 1. Фільтрація за статусом 'В роботі' та сортування за вартістю (синтаксис методів) ---");
            var activeOrders = manager.FilterOrdersByStatusSorted("В роботі");
            foreach (var order in activeOrders)
            {
                Console.WriteLine($"[{order.Status}] {order.Vehicle.Brand} {order.Vehicle.Model} | {order.RepairType} | {order.TotalCost} грн");
            }

            Console.WriteLine("\n--- 2. Фільтрація за типом ремонту 'Планове ТО' (запитний синтаксис LINQ) ---");
            var maintenanceOrders = manager.FilterOrdersByRepairTypeQuerySyntax("Планове ТО");
            foreach (var order in maintenanceOrders)
            {
                Console.WriteLine($"[{order.RepairType}] {order.Customer.Name} -> {order.Vehicle.Brand} {order.Vehicle.Model} ({order.TotalCost} грн)");
            }

            Console.WriteLine("\n--- 3. Проєктування замовлень (Select) ---");
            var projections = manager.GetOrdersProjection();
            foreach (var item in projections)
            {
                Console.WriteLine($"Клієнт: {item.ClientName} | Авто: {item.VehicleInfo} | Сума: {item.Cost} грн");
            }

            Console.WriteLine("\n--- 4. Групування за типом ремонту (GroupBy + Count + Sum) ---");
            var stats = manager.GetRepairTypeStatistics();
            foreach (var group in stats)
            {
                Console.WriteLine($"Тип ремонту: {group.RepairType} | Кількість: {group.OrdersCount} | Загальна вартість: {group.TotalCost} грн");
            }

            Console.WriteLine("\n--- 5. Відкладене виконання та матеріалізація через ToList() ---");
            var deferredQuery = manager.OrderRepository.GetAll()
                .Where(o => o.Status == "В роботі")
                .Select(o => $"{o.Customer.Name} - {o.Vehicle.Brand} {o.Vehicle.Model}");

            List<string> materializedList = deferredQuery.ToList();

            Car car5 = new Car("Ford", "Focus", 2022, 4);
            ServiceOrder order5 = new ServiceOrder(customer2, car5, "Діагностика", "В роботі");
            manager.EnqueueOrder(order5);

            Console.WriteLine($"Результат після матеріалізації ToList() (зафіксовано до додавання нового замовлення): {materializedList.Count} елементів");
            foreach (var item in materializedList)
            {
                Console.WriteLine($"  * {item}");
            }

            Console.WriteLine($"Результат відкладеного запиту (виконується під час foreach уже після додавання): {deferredQuery.Count()} елементів");
            foreach (var item in deferredQuery)
            {
                Console.WriteLine($"  * {item}");
            }
        }
    }
}
Console.WriteLine("\n=== ЛАБОРАТОРНА РОБОТА №9 ===");

// Створюємо незмінне зведення (record) з record struct для вартості та пробігу
var snap1 = new AutoServiceApp.WorkOrderSnapshot(
    OrderNumber: "ORD-2026-014",
    Vin: "WVWZZZ1KZ6W123456",
    Status: "InProgress",
    Cost: new AutoServiceApp.RepairCost(3500m),
    VehicleMileage: new AutoServiceApp.Mileage(145000),
    CompletedAt: null,
    VehicleNote: null
);

// Копіювання через with (оригінал snap1 не змінюється)
var snap2 = AutoServiceApp.WorkOrderAnalyzer.WithNewCost(snap1, 12500m) with
{
    Status = "Completed",
    CompletedAt = DateTime.Today
};

Console.WriteLine($"Оригінал: {snap1.OrderNumber}, {snap1.Cost}, {snap1.VehicleMileage}");
Console.WriteLine($"Стан: {AutoServiceApp.WorkOrderAnalyzer.GetCompletionInfo(snap1)}");
Console.WriteLine($"Примітка: {AutoServiceApp.WorkOrderAnalyzer.GetVehicleNoteText(snap1)}");
Console.WriteLine($"Класифікація 1: {AutoServiceApp.WorkOrderAnalyzer.ClassifyOrder(snap1)}");

Console.WriteLine($"\nКопія (with): {snap2.OrderNumber}, {snap2.Cost}");
Console.WriteLine($"Стан: {AutoServiceApp.WorkOrderAnalyzer.GetCompletionInfo(snap2)}");
Console.WriteLine($"Класифікація 2: {AutoServiceApp.WorkOrderAnalyzer.ClassifyOrder(snap2)}");
Console.WriteLine($"snap1 == snap2 ? {snap1 == snap2}");

// Перевірка діапазонів (..) та індексу з кінця (^)
Console.WriteLine($"\nVIN префікс: {AutoServiceApp.WorkOrderAnalyzer.GetVinPrefix(snap1.Vin)}");
Console.WriteLine($"VIN останні 4: {AutoServiceApp.WorkOrderAnalyzer.GetVinLastFour(snap1.Vin)}");
Console.WriteLine($"Код замовлення: {AutoServiceApp.WorkOrderAnalyzer.GetOrderShortCode(snap1.OrderNumber)}");
Console.WriteLine($"Короткий VIN ('AB'): {AutoServiceApp.WorkOrderAnalyzer.GetVinLastFour("AB")}");