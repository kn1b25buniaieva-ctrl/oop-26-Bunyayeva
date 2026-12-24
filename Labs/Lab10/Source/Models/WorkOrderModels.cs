using System;

namespace AutoServiceApp
{
    // record struct (тип значень) — для компактних грошових та числових величин
    public readonly record struct RepairCost(decimal Amount)
    {
        public override string ToString() => $"{Amount:F2} грн";
    }

    public readonly record struct Mileage(int Kilometers)
    {
        public override string ToString() => $"{Kilometers:N0} км";
    }

    // record (тип посилань із порівнянням за значенням) — незмінне зведення замовлення
    public sealed record WorkOrderSnapshot(
        string OrderNumber,
        string Vin,
        string Status,
        RepairCost Cost,
        Mileage VehicleMileage,
        DateTime? CompletedAt,   // необов'язкова дата завершення (nullable)
        string? VehicleNote      // необов'язкова примітка про авто (nullable)
    );
}