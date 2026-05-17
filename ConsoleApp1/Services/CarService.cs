using ConsoleApp1.Data;
using ConsoleApp1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Services
{
    internal class CarService
    {
        public int GetCount()
        {
            AppDbContext context = new();
            var cars = context.GetAllCars();
            return cars.Length;
        }
        public Car GetById(int id)
        {
            AppDbContext context = new();
            var cars = context.GetAllCars();
            return Array.Find(cars, m => m.ID == id);
        
        
        }

        public Car[]GetCarByBrand(string brand )
        {
            AppDbContext context = new();
            var cars = context.GetAllCars();
            return Array.FindAll(cars, m => m.Brand == brand);
        }
    }
}
