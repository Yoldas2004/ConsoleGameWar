using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleWars
{
   internal class Player
    {
       private int _health = 100;
      private  string _name = "";
        Random ran = new Random();
       private int _attack ;
        


        public string Name { get => _name; set => _name = value; }
        public int Attack { get => _attack; set => _attack = value; }
        public int Health { get => _health; set => _health = value; }

        public Player(string name)
        {
            Name = name;
            Attack = ran.Next(1,10);
            //_attack = attack;
            Console.WriteLine("Player name :"+ Name);
            Console.WriteLine("You attacked "+ Attack +"damage");
           
        }
    }
}
