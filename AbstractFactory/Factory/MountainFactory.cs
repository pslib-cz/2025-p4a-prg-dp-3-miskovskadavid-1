using AbstractFactory.Factory.Enemy;
using AbstractFactory.Factory.Location;
using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory
{
    internal class MountainFactory: IWordFactory
    {
        public ILocation CreateLocation() => new Mountain();
        public IEnemy CreateEnemy() => new Golem();
    }
}
