using System;
using System.Collections.Generic;
using System.Text;
using TestConsole1.Shared;

namespace TestConsole1.Models.Cars
{
    public class Car : Entity
    {
        private Car(int id,
            string name) : base(id)
        {
            Name = name;
        }

        public Car Create(int id, string name)
        {
            return new Car(id, name);
        }

        public string Name { get; private set; }

    }
}
