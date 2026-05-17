using ConsoleApp1.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Controller
{
    internal class CarController
    {
        public void ExecuteCount()
        {
            CarService carService = new();
            var data = carService.GetCount();
            Console.WriteLine(data);
        }

        public void ExecuteGetById()
        {
            Console.WriteLine("Enter the id");
        id: string idStr = Console.ReadLine();
            if (!int.TryParse(idStr, out int id)) 
            {
                Console.WriteLine("Please enter the correect format");
                goto id;
            }
            CarService carService = new();
            var cars = carService.GetById(id);
            Console.WriteLine($"{cars.Brand}  {cars.Model}");



        }
        public void ExecuteBrand()
        {
            CarService carService = new();
            var data = carService.GetCarByBrand("BMW");
            foreach (var item in data)
            {
                Console.WriteLine($"{item.Speed},{item.Year},{item.Color}");
            }
        }
    }
}
