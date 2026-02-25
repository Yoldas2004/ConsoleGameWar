namespace ConsoleWars
{
    internal class Program
    {
        



        static void Main(string[] args)
        {
            bool keepGoing=true;
            void Game()
            {
                Enemy enemy = new Enemy("Goblin", 39);
                Enemy enemy1 = new Enemy("King", 52);
                Player player1 = new Player("Default");
                string strategy;
                int path;
                Console.WriteLine("Welcome to ConsoleWars");
                Console.WriteLine("Please enter your hero's name");
                player1.Name = Console.ReadLine();
                Console.WriteLine("There are 2 path aheads of you chose 1 or 2");
                path = int.Parse(Console.ReadLine());
                if (path == 1)
                {
                    Console.WriteLine("Now you're inside  the forest");
                    Console.WriteLine("Enemy ahead choose do you want to attack or defend");
                    strategy = (Console.ReadLine());
                    if (strategy == "attack")
                    {
                        Console.WriteLine($"You damaged {player1.Attack}");
                        enemy.Health = enemy.Health - player1.Attack;
                        Console.WriteLine($"Enemy health is{enemy.Health} ");
                    }
                    else if (strategy == "defend")
                    {
                        Console.WriteLine($"Enemy {enemy.EnemyType} attacked {enemy.Attack}");
                        player1.Health = player1.Health - enemy.Attack;
                        Console.WriteLine($"Your health is {player1.Health}");
                    }
                }
                else
                {
                    Console.WriteLine("Now you're inside the cave ");
                    Console.WriteLine("Enemy ahead choose do you want to attack or defend");
                    strategy = (Console.ReadLine());
                    if (strategy == "attack")
                    {
                        Console.WriteLine($"You damaged {player1.Attack}");
                        enemy.Health = enemy.Health - player1.Attack;
                        Console.WriteLine($"Enemy health is{enemy.Health} ");
                    }
                    else if (strategy == "defend")
                    {
                        Console.WriteLine($"Enemy {enemy.EnemyType} attacked {enemy.Attack}");
                        player1.Health = player1.Health - enemy.Attack;
                        Console.WriteLine($"Your health is {player1.Health}");
                    }
                   

                }
                while (keepGoing==true)
                {
                    Console.WriteLine("Your turn chose attack or defend");
                   
                    strategy = (Console.ReadLine());
                    if (strategy == "attack")
                    {
                        Console.WriteLine($"You damaged {player1.Attack}");
                        enemy.Health = enemy.Health - player1.Attack;
                        Console.WriteLine($"Enemy health is{enemy.Health} ");
                    }
                    else if (strategy == "defend")
                    {
                        Console.WriteLine($"Enemy {enemy.EnemyType} attacked {enemy.Attack}");
                        player1.Health = player1.Health - enemy.Attack;
                        Console.WriteLine($"Your health is {player1.Health}");
                    }

                    if (player1.Health == 0)
                    {
                        Console.WriteLine("Do you want to play ");
                        keepGoing = bool.Parse(Console.ReadLine());

                    }

                }







            }

            Game();
         
        }
       
    }
}
