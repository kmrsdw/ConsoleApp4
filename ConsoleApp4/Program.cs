using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQTasks
{
    class Program
    {
        static void Main(string[] args)
        {
            
            // Завдання 1
            

            string[] countries1 = { "Україна", "США", "Німеччина", "Франція", "Італія" };
            string[] countries2 = { "США", "Іспанія", "Італія", "Канада" };

            var difference =
                from country in countries1
                where !countries2.Contains(country)
                select country;

            Console.WriteLine("Різниця масивів:");
            foreach (var item in difference)
                Console.WriteLine(item);

            var intersection =
                from country in countries1
                where countries2.Contains(country)
                select country;

            Console.WriteLine("\nПеретин масивів:");
            foreach (var item in intersection)
                Console.WriteLine(item);

            var union =
                (from country in countries1
                 select country)
                 .Union(from country in countries2
                        select country);

            Console.WriteLine("\nОб'єднання масивів:");
            foreach (var item in union)
                Console.WriteLine(item);

            var unique =
                (from country in countries1
                 select country).Distinct();

            Console.WriteLine("\nБез повторень:");
            foreach (var item in unique)
                Console.WriteLine(item);

            
            // Завдання 2
            

            Device[] devices1 =
            {
                new Device("iPhone", "Apple", 1000),
                new Device("Galaxy", "Samsung", 900),
                new Device("Xperia", "Sony", 700)
            };

            Device[] devices2 =
            {
                new Device("MacBook", "Apple", 2000),
                new Device("TV", "LG", 1500),
                new Device("Monitor", "Samsung", 400)
            };

            var deviceDifference =
                from d1 in devices1
                where !(from d2 in devices2
                        select d2.Manufacturer).Contains(d1.Manufacturer)
                select d1;

            Console.WriteLine("\nРізниця пристроїв:");
            foreach (var item in deviceDifference)
                Console.WriteLine(item.Name);

            var deviceIntersection =
                from d1 in devices1
                where (from d2 in devices2
                       select d2.Manufacturer).Contains(d1.Manufacturer)
                select d1;

            Console.WriteLine("\nПеретин пристроїв:");
            foreach (var item in deviceIntersection)
                Console.WriteLine(item.Name);

            var deviceUnion =
                devices1.Concat(devices2)
                        .GroupBy(x => x.Manufacturer)
                        .Select(g => g.First());

            Console.WriteLine("\nОб'єднання пристроїв:");
            foreach (var item in deviceUnion)
                Console.WriteLine(item.Name);

            
            // Завдання 3
            

            List<Phone> phones = new List<Phone>
            {
                new Phone("iPhone 13", "Apple", 1200, new DateTime(2021, 9, 1)),
                new Phone("iPhone 10", "Apple", 700, new DateTime(2018, 5, 1)),
                new Phone("Galaxy S22", "Samsung", 1000, new DateTime(2022, 2, 1)),
                new Phone("Galaxy A50", "Samsung", 350, new DateTime(2019, 6, 1)),
                new Phone("Xperia Z", "Sony", 500, new DateTime(2017, 3, 1)),
                new Phone("Redmi Note", "Xiaomi", 250, new DateTime(2020, 7, 1)),
                new Phone("Pixel 8", "Google", 900, new DateTime(2023, 1, 1))
            };

            Console.WriteLine("\nКількість телефонів:");
            Console.WriteLine(phones.Count());

            Console.WriteLine("\nКількість телефонів дорожче 100:");
            Console.WriteLine(phones.Count(p => p.Price > 100));

            Console.WriteLine("\nКількість телефонів від 400 до 700:");
            Console.WriteLine(phones.Count(p => p.Price >= 400 && p.Price <= 700));

            Console.WriteLine("\nКількість телефонів Apple:");
            Console.WriteLine(phones.Count(p => p.Manufacturer == "Apple"));

            var minPhone = phones.OrderBy(p => p.Price).First();

            Console.WriteLine("\nТелефон з мінімальною ціною:");
            Console.WriteLine(minPhone.Name);

            var maxPhone = phones.OrderByDescending(p => p.Price).First();

            Console.WriteLine("\nТелефон з максимальною ціною:");
            Console.WriteLine(maxPhone.Name);

            var oldestPhone = phones.OrderBy(p => p.ReleaseDate).First();

            Console.WriteLine("\nНайстаріший телефон:");
            Console.WriteLine(oldestPhone.Name);

            var newestPhone = phones.OrderByDescending(p => p.ReleaseDate).First();

            Console.WriteLine("\nНайновіший телефон:");
            Console.WriteLine(newestPhone.Name);

            Console.WriteLine("\nСередня ціна:");
            Console.WriteLine(phones.Average(p => p.Price));

            
            // Завдання 4
           

            Console.WriteLine("\n5 найдорожчих:");

            var expensive =
                phones.OrderByDescending(p => p.Price)
                      .Take(5);

            foreach (var item in expensive)
                Console.WriteLine(item.Name);

            Console.WriteLine("\n5 найдешевших:");

            var cheap =
                phones.OrderBy(p => p.Price)
                      .Take(5);

            foreach (var item in cheap)
                Console.WriteLine(item.Name);

            Console.WriteLine("\n3 найстаріші:");

            var oldPhones =
                phones.OrderBy(p => p.ReleaseDate)
                      .Take(3);

            foreach (var item in oldPhones)
                Console.WriteLine(item.Name);

            Console.WriteLine("\n3 найновіші:");

            var newPhones =
                phones.OrderByDescending(p => p.ReleaseDate)
                      .Take(3);

            foreach (var item in newPhones)
                Console.WriteLine(item.Name);

            // Завдання 5
           

            Console.WriteLine("\nСтатистика виробників:");

            var manufacturerStats =
                from phone in phones
                group phone by phone.Manufacturer into g
                select new
                {
                    Manufacturer = g.Key,
                    Count = g.Count()
                };

            foreach (var item in manufacturerStats)
                Console.WriteLine($"{item.Manufacturer} - {item.Count}");

            Console.WriteLine("\nСтатистика моделей:");

            var modelStats =
                from phone in phones
                group phone by phone.Name into g
                select new
                {
                    Model = g.Key,
                    Count = g.Count()
                };

            foreach (var item in modelStats)
                Console.WriteLine($"{item.Model} - {item.Count}");

            Console.WriteLine("\nСтатистика по роках:");

            var yearStats =
                from phone in phones
                group phone by phone.ReleaseDate.Year into g
                select new
                {
                    Year = g.Key,
                    Count = g.Count()
                };

            foreach (var item in yearStats)
                Console.WriteLine($"{item.Year} - {item.Count}");
        }
    }

    class Device
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }

        public Device(string name, string manufacturer, decimal price)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
        }
    }

    class Phone
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }

        public Phone(string name, string manufacturer, decimal price, DateTime releaseDate)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ReleaseDate = releaseDate;
        }
    }
}