using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory.Location
{
    internal class Mountain: ILocation
    {
        public string Name => "Nízký kopeček";
    }
}
