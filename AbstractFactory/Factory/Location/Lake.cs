using System;
using System.Collections.Generic;
using System.Text;
using AbstractFactory.Interfaces;
namespace AbstractFactory.Factory.Location
{
    internal class Lake: ILocation
    {
        public string Name => "Tichá Jezírka";
    }
}
