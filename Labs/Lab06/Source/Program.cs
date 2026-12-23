using System;
using AutoServiceApp.Models;

namespace AutoServiceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА №6: GENERICS ТА КОЛЕКЦІЇ .NET ===\n");

            ServiceStationManager manager = new ServiceStationManager();

            // Створюємо автомобілі та клієнтів
            Car car1 = new Car("Toyota", "Camry", 2021, 4);
            Car car2 = new Car("BMW", "X5", 2023, 5);
            Car car3 = new Car("Audi", "A6", 2020, 4);

            Customer customer1 = new Customer("Олександр Коваленко", "+380671112233");
            Customer customer2 = new Customer("Марія Шевченко", "+380509998877");

            // 1. Dictionary<string, Car>: реєстрація та пошук авто за державним номером
            Console.WriteLine("--- 1. Пошук авто за держномером у Dictionary<string, Car> ---");
            manager.RegisterCar("AA1234BB", car1);
            manager.RegisterCar("KA5678CI", car2);
            manager.RegisterCar("BC9012AK", car3);

            string searchPlate = "KA5678CI";
            Car? foundCar = manager.FindCarByPlate(searchPlate);
            if (foundCar != null)
            {
                Console.WriteLine($"Знайдено авто за номером {searchPlate}: {foundCar.Brand} {foundCar.Model} ({foundCar.Year} р.в.)");
            }
            else
            {
                Console.WriteLine($"Авто з номером {searchPlate} не знайдено.");
            }

            Car? missingCar = manager.FindCarByPlate("XX0000XX");
            Console.WriteLine($"Пошук неіснуючого номера XX0000XX: {(missingCar == null ? "не знайдено" : missingCar.Model)}");

            // 2. Repository<ServiceOrder> та Queue<ServiceOrder>: додавання замовлень у чергу
            Console.WriteLine("\n--- 2. Репозиторій Repository<ServiceOrder> та черга Queue<ServiceOrder> ---");
            ServiceOrder order1 = new ServiceOrder(customer1, car1);
            order1.AddOperation("Заміна моторної оливи");
            order1.AddOperation("Діагностика ходової");

            ServiceOrder order2 = new ServiceOrder(customer2, car2);
            order2.AddOperation("Комп'ютерна діагностика");

            ServiceOrder order3 = new ServiceOrder(customer1, car3);
            order3.AddOperation("Заміна гальмівних колодок");

            manager.EnqueueOrder(order1);
            manager.EnqueueOrder(order2);
            manager.EnqueueOrder(order3);

            Console.WriteLine($"Усього замовлень у репозиторії: {manager.OrderRepository.Count}");
            Console.WriteLine($"Замовлень у черзі на обслуговування: {manager.QueueCount}");

            // 3. Ітератор IEnumerable<ServiceOrder> з yield return
            Console.WriteLine("\n--- 3. Перебір черги замовлень (IEnumerable<ServiceOrder> + yield return) ---");
            int position = 1;
            foreach (var order in manager.GetQueuedOrders())
            {
                Console.WriteLine($"#{position++} у черзі: Клієнт {order.Customer.Name} -> Авто {order.Vehicle.Brand} {order.Vehicle.Model}");
            }

            // 4. Обробка черги за принципом FIFO (Dequeue)
            Console.WriteLine("\n--- 4. Обслуговування першого замовлення з черги (FIFO) ---");
            ServiceOrder? nextOrder = manager.ProcessNextOrder();
            if (nextOrder != null)
            {
                Console.WriteLine($"Взято в роботу: {nextOrder.Vehicle.Brand} {nextOrder.Vehicle.Model} (клієнт: {nextOrder.Customer.Name})");
            }
            Console.WriteLine($"Залишилося замовлень у черзі: {manager.QueueCount}");

            // 5. Фільтрація через Repository<T>.Find(...) та yield return
            Console.WriteLine("\n--- 5. Пошук усіх замовлень клієнта 'Олександр Коваленко' ---");
            foreach (var order in manager.GetOrdersByCustomer("Олександр Коваленко"))
            {
                Console.WriteLine($"- Замовлення для {order.Vehicle.Brand} {order.Vehicle.Model} ({order.Vehicle.Year} р.в.)");
            }
        }
    }
}