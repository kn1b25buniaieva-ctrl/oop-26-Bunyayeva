using System;
using AutoServiceApp.Models;

namespace AutoServiceApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА №5: УЗАГАЛЬНЕНІ ТИПИ ТА МЕТОДИ В C# ===\n");

            Car car1 = new Car("Toyota", "Camry", 2021, 4);
            Car car2 = new Car("BMW", "X5", 2023, 5);
            Truck truck = new Truck("Volvo", "FH16", 2019, 18.5);
            Motorcycle moto = new Motorcycle("BMW", "R1250", 2022, false);

            Console.WriteLine("--- 1. Узагальнений результат операції OperationResult<T> ---");
            
            car1.IsUnderRepair = true;
            OperationResult<Car> carServiceResult = OperationResult<Car>.Success(
                car1, 
                $"Автомобіль {car1.Brand} {car1.Model} успішно прийнято в ремонт."
            );

            OperationResult<Truck> failedTruckResult = OperationResult<Truck>.Failure(
                $"Помилка обслуговування {truck.Brand} {truck.Model}: відсутній вільний підйомник для вантажівок."
            );

            Console.WriteLine($"Успіх: {carServiceResult.IsSuccess} | Повідомлення: {carServiceResult.Message}");
            if (carServiceResult.Value != null)
            {
                Console.WriteLine($"Об'єкт результату: {carServiceResult.Value.Brand} {carServiceResult.Value.Model}");
            }

            Console.WriteLine($"Успіх: {failedTruckResult.IsSuccess} | Повідомлення: {failedTruckResult.Message}");

            Console.WriteLine("\n--- 2. Узагальнений метод вибору ChooseBy<T, TKey> ---");
            
            Car newerCar = VehicleGenericsHelper.ChooseBy(car1, car2, c => c.Year);
            Console.WriteLine($"Новіший автомобіль (за роком випуску): {newerCar.Brand} {newerCar.Model} ({newerCar.Year} р.в.)");

            Vehicle moreExpensiveService = VehicleGenericsHelper.ChooseBy<Vehicle, decimal>(
                truck, 
                moto, 
                v => v.GetServiceCost()
            );
            Console.WriteLine($"Дорожче обслуговування: {moreExpensiveService.Brand} {moreExpensiveService.Model} ({moreExpensiveService.GetServiceCost()} грн)");

            Console.WriteLine("\n--- 3. Узагальнений метод опису DescribeVehicle<T> (where T : Vehicle) ---");
            Console.WriteLine(VehicleGenericsHelper.DescribeVehicle(car1));
            Console.WriteLine(VehicleGenericsHelper.DescribeVehicle(truck));
            Console.WriteLine(VehicleGenericsHelper.DescribeVehicle(moto));
        }
    }
}