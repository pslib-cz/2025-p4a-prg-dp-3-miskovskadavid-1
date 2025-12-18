using AbstractFactory.Factory.Enemy;
using AbstractFactory.Factory.Location;
using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory
{
    internal class LakeFactory : IWordFactory
    {
        public ILocation CreateLocation() => new Lake();


        public IEnemy CreateEnemy() => new Shark();
      
    }
}
