using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Model
{
    internal class Car : BaseEntity
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }
        public int Id { get; internal set; }
    }
}
