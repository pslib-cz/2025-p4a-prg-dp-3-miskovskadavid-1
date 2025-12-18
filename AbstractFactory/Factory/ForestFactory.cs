using System;
using System.Collections.Generic;
using System.Text;
using AbstractFactory.Interfaces;
using AbstractFactory.Factory.Enemy;
using AbstractFactory.Factory.Location;
namespace AbstractFactory.Factory
{
    internal class ForestFactory : IWordFactory
    {
        public IEnemy CreateEnemy() => new Bandit();

        public ILocation CreateLocation() => new Forest();
    }
}
