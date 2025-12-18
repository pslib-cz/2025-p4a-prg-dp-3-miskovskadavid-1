using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory.Enemy
{
    internal class Shark: IEnemy
    {
        public string Name => "Žralok Čeněk";
    }
}
