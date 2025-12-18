using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory.Enemy
{
    internal class Golem: IEnemy
    {
        public string Name => "Golem Kamínek";
    }
}
