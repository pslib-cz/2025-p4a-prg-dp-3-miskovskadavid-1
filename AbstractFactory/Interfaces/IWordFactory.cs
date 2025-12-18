using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Interfaces
{
    internal interface IWordFactory
    {
        ILocation CreateLocation();
        IEnemy CreateEnemy();
    }
}
