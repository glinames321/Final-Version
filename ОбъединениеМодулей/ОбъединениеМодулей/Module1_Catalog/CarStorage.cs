using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Module1_Catalog
{
    public class CarStorage
    {
        private readonly string filePath;
        private List<Car> cars = new List<Car>();
        private int nextId = 1;

        public CarStorage()
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cars.txt");
            Load();
        }

        private void Load()
        {
            cars.Clear(); nextId = 1;
            if (!File.Exists(filePath))
            {
                cars.Add(new Car
                {
                    ID = 1,
                    Brand = "Toyota",
                    Model = "Camry",
                    Year = "2023",
                    VIN = "JT1234567890ABCDE",
                    Color = "Белый",
                    Trim = "Люкс",
                    Prise = "2500000",
                    Status = "В наличии",
                    EngineVolume = "2.5",
                    Horsepower = "181",
                    Transmission = "Автомат"
                });
                cars.Add(new Car
                {
                    ID = 2,
                    Brand = "Kia",
                    Model = "Rio",
                    Year = "2022",
                    VIN = "KNA1234567890XYZ",
                    Color = "Чёрный",
                    Trim = "Комфорт",
                    Prise = "1350000",
                    Status = "Забронировано",
                    EngineVolume = "1.6",
                    Horsepower = "123",
                    Transmission = "Механика"
                });
                nextId = 3; Save(); return;
            }

            foreach (var line in File.ReadAllLines(filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split('|');
                if (p.Length < 12) continue;
                var car = new Car
                {
                    ID = int.Parse(p[0]),
                    Brand = p[1],
                    Model = p[2],
                    Year = p[3],
                    VIN = p[4],
                    Color = p[5],
                    Trim = p[6],
                    Prise = p[7],
                    Status = p[8],
                    EngineVolume = p[9],
                    Horsepower = p[10],
                    Transmission = p[11]
                };
                cars.Add(car);
                if (car.ID >= nextId) nextId = car.ID + 1;
            }
        }

        private void Save()
        {
            var sb = new StringBuilder();
            foreach (var c in cars)
                sb.AppendLine(string.Join("|", new[]
                {
                    c.ID.ToString(), c.Brand, c.Model, c.Year, c.VIN, c.Color,
                    c.Trim, c.Prise, c.Status, c.EngineVolume, c.Horsepower, c.Transmission
                }));
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public int AddCar(Car car)
        {
            if (string.IsNullOrWhiteSpace(car.Brand) || string.IsNullOrWhiteSpace(car.Model) || string.IsNullOrWhiteSpace(car.VIN))
                throw new Exception("Марка, Модель и VIN обязательны!");
            if (!decimal.TryParse(car.Prise, out decimal price) || price <= 0)
                throw new Exception("Цена должна быть числом больше 0!");
            if (cars.Any(c => c.VIN.Equals(car.VIN, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Автомобиль с таким VIN уже существует!");
            car.ID = nextId++;
            cars.Add(car);
            Save();
            return car.ID;
        }

        public void UpdateCarPrice(int carId, decimal newPrice)
        {
            if (newPrice <= 0) throw new Exception("Цена должна быть > 0");
            var car = cars.FirstOrDefault(c => c.ID == carId);
            if (car == null) throw new Exception("Авто не найдено");
            car.Prise = newPrice.ToString();
            Save();
        }

        public List<Car> SearchCars(string brand = null, decimal? maxPrice = null, string status = null)
        {
            IEnumerable<Car> query = cars;
            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(c =>
                    c.Brand.IndexOf(brand, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    c.Model.IndexOf(brand, StringComparison.OrdinalIgnoreCase) >= 0);
            if (maxPrice.HasValue && maxPrice.Value > 0)
                query = query.Where(c => decimal.TryParse(c.Prise, out decimal p) && p <= maxPrice.Value);
            if (!string.IsNullOrWhiteSpace(status) && status != "Все")
                query = query.Where(c => c.Status == status);
            return query.ToList();
        }

        public void ChangeStatus(int carId, string newStatus)
        {
            string[] valid = { "В наличии", "Забронировано", "Продано" };
            if (Array.IndexOf(valid, newStatus) < 0) throw new Exception("Недопустимый статус");
            var car = cars.FirstOrDefault(c => c.ID == carId);
            if (car == null) throw new Exception("Авто не найдено");
            car.Status = newStatus;
            Save();
        }
    }
}