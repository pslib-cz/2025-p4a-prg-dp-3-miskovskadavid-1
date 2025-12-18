using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory.Location
{
    internal class Forest : ILocation
    {
        public string Name => "Temný Les";
    }
}
