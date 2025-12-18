using AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractFactory.Factory.Enemy
{
    internal class Bandit: IEnemy
    {
        public string Name => "Loupežník Pepa";
    }
}
