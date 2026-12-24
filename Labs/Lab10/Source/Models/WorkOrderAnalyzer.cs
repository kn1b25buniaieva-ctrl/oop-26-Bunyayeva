using System;

namespace AutoServiceApp
{
    public static class WorkOrderAnalyzer
    {
        // Безпечна обробка nullable дати завершення
        public static string GetCompletionInfo(WorkOrderSnapshot snapshot) =>
            snapshot.CompletedAt switch
            {
                DateTime dt => $"Завершено: {dt:dd.MM.yyyy}",
                null => "Ремонт ще не завершено"
            };

        // Безпечна обробка nullable примітки
        public static string GetVehicleNoteText(WorkOrderSnapshot snapshot) =>
            snapshot.VehicleNote is { Length: > 0 } note
                ? note
                : "Приміток до автомобіля немає";

        // Класифікація статусу та вартості через switch-вираз (pattern matching)
        public static string ClassifyOrder(WorkOrderSnapshot snapshot) =>
            snapshot switch
            {
                { Status: "Completed", Cost.Amount: >= 10000m } => "Завершене дороговартісне замовлення",
                { Status: "Completed", Cost.Amount: >= 2000m }  => "Завершене стандартне замовлення",
                { Status: "Completed" }                         => "Завершене дрібне замовлення",
                { Status: "InProgress", Cost.Amount: >= 5000m } => "У роботі (великий ремонт)",
                { Status: "InProgress" }                        => "У роботі (поточний ремонт)",
                { Status: "Cancelled" }                         => "Скасовано",
                _                                               => "Невідомий статус"
            };

        // Діапазони (..) та індекс з кінця (^) з перевіркою коротких рядків
        public static string GetVinPrefix(string? vin) =>
            vin is { Length: >= 3 } ? vin[..3] : (vin ?? "Немає VIN");

        public static string GetVinLastFour(string? vin) =>
            vin is { Length: >= 4 } ? vin[^4..] : (vin ?? "Немає VIN");

        public static string GetOrderShortCode(string orderNumber) =>
            orderNumber.Length >= 5 ? orderNumber[..5] : orderNumber;

        // Створення зміненої копії через вираз with (оригінал не змінюється)
        public static WorkOrderSnapshot WithNewCost(WorkOrderSnapshot snapshot, decimal newAmount) =>
            snapshot with { Cost = new RepairCost(newAmount) };
    }
}