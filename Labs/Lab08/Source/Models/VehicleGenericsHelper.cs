using System;

namespace AutoServiceApp
{
    public static class VehicleGenericsHelper
    {
        public static T ChooseBy<T, TKey>(T first, T second, Func<T, TKey> selector)
            where TKey : IComparable<TKey>
        {
            return selector(first).CompareTo(selector(second)) >= 0
                ? first
                : second;
        }
        public static string DescribeVehicle<T>(T vehicle)
            where T : Vehicle
        {
            string status = vehicle.IsUnderRepair ? "у ремонті" : "готовий до видачі";
            return $"[{vehicle.GetType().Name}] {vehicle.Brand} {vehicle.Model} ({vehicle.Year} р.в.) — статус: {status}, вартість ТО: {vehicle.GetServiceCost()} грн";
        }
    }
}