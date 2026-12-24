using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoServiceApp
{
    // Підписник на подію: оновлює чергу робіт після зміни статусу (Підзадача 3)
    public class WorkQueueNotifier
    {
        public void HandleStatusChanged(object? sender, OrderStatusChangedEventArgs e)
        {
            Console.WriteLine(
                $"[Сповіщення черги робіт] {e.VehicleInfo}: статус змінено '{e.OldStatus}' -> '{e.NewStatus}'"
            );
        }
    }

    // Допоміжний клас із Predicate<T> та лямбда-виразами (Підзадача 1 і 3)
    public static class OrderQueries
    {
        // Пошук замовлень за переданим делегатом Predicate<ServiceOrder>
        public static List<ServiceOrder> FindOrders(
            IEnumerable<ServiceOrder> orders,
            Predicate<ServiceOrder> condition)
        {
            return orders.Where(o => condition(o)).ToList();
        }

        // Обчислення загальної вартості вибраних замовлень за допомогою Func та лямбда-виразу
        public static decimal CalculateTotalCost(IEnumerable<ServiceOrder> orders)
        {
            Func<ServiceOrder, decimal> getCost = o => o.TotalCost;
            return orders.Sum(o => getCost(o));
        }
    }
}