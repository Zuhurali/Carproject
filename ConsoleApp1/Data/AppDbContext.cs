using ConsoleApp1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Data
{
    internal class AppDbContext
    {
        public Car[] GetAllCars()
        {
            Car car1 = new();
            car1.ID = 1;
            car1.Brand = "BMW";
            car1.Model = "BMW X5";
            car1.Color = "White";
            car1.Year = 2020;
            car1.Speed = 290;

            Car car2 = new();
            car2.ID = 2;
            car2.Brand = "Lada";
            car2.Model = "2107";
            car2.Color = "Black";
            car2.Year = 1980;
            car2.Speed = 110;

            Car car3 = new();
            car3.ID = 3;
            car3.Brand = "Rolls Royce";
            car3.Model = "Ghost";
            car3.Color = "Black";
            car3.Year = 2024;
            car3.Speed = 250;


            Car[] cars = [car1, car2, car3];
            return cars;
        }
    }
}
