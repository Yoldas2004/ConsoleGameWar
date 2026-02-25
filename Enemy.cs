using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleWars
{
    internal class Enemy
    {
        int _health = 100;
        Random enemyRandom = new Random();
        int _attack;
        string enemyType = "";

        public int Health { get; set; }
        public int Attack { get; set; }
        public string EnemyType { get; set; }
        public Enemy(string enemyType, int health)
        {
            Health = health;
            EnemyType = enemyType;
            Attack = enemyRandom.Next(1, 10);

        }

    }
}
