using System;
using System.Collections.Generic;
using System.Threading;

namespace EpicBattleRPG
{
 
    public interface ILiving { int Health { get; set; } void TakeDamage(int damage); }
    public interface IAttacker { int Damage { get; set; } void Attack(ILiving target); }
    public interface IConsumable { void Use(Creature user); } 

    public abstract class Creature : ILiving
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Energy { get; set; }
        public bool IsAlive { get { return Health > 0; } }
        protected static Random rnd = new Random();

        public abstract void DisplayStatus();

        protected void DrawBar(int current, int max, ConsoleColor color)
        {
            Console.Write("[");
            Console.ForegroundColor = color;
            int bars = (int)((double)current / max * 20);
            if (bars < 0) bars = 0;
            for (int i = 0; i < 20; i++)
            {
                if (i < bars) Console.Write("■");
                else Console.Write("-");
            }
            Console.ResetColor();
            Console.Write("] " + current + "/" + max);
        }

        public virtual void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }
    }

   
    public class HealthPotion : IConsumable
    {
        public void Use(Creature user)
        {
            user.Health += 40;
            if (user.Health > user.MaxHealth) user.Health = user.MaxHealth;
            Console.WriteLine("🧪 " + user.Name + " выпил зелье! +40 HP");
        }
    }

    
    public class Hero : Creature, IAttacker
    {
        public int Damage { get; set; }
        public int Potions { get; set; }

        public Hero(string name)
        {
            Name = name; MaxHealth = 100; Health = 100;
            Damage = 20; Energy = 50; Potions = 1;
        }

        public void Attack(ILiving target)
        {
            if (Energy < 10) { Console.WriteLine("❌ Нет сил для атаки! Нужно отдохнуть."); return; }
            Energy -= 10;
            int crit = rnd.Next(1, 101) <= 15 ? 2 : 1; 
            target.TakeDamage(Damage * crit);
            Console.WriteLine(crit > 1 ? "💥 КРИТИЧЕСКИЙ УДАР!" : "⚔️ Вы нанесли удар!");
        }

        public override void DisplayStatus()
        {
            Console.WriteLine("\n--- ГЕРОЙ: " + Name + " ---");
            Console.Write("HP:  "); DrawBar(Health, MaxHealth, ConsoleColor.Green);
            Console.Write("\nNRG: "); DrawBar(Energy, 50, ConsoleColor.Yellow);
            Console.WriteLine("\nЗелья: " + Potions);
        }
    }

    public class Dragon : Creature, IAttacker
    {
        public int Damage { get; set; }
        public Dragon(string name) { Name = name; MaxHealth = 200; Health = 200; Damage = 15; }

        public void Attack(ILiving target)
        {
            Console.WriteLine("🔥 Дракон выдыхает пламя!");
            target.TakeDamage(Damage + rnd.Next(-5, 10));
        }

        public override void DisplayStatus()
        {
            Console.WriteLine("\n--- БОСС: " + Name + " ---");
            Console.Write("HP:  "); DrawBar(Health, MaxHealth, ConsoleColor.Red);
            Console.WriteLine();
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("   BATTLE ARENA: THE DRAGON SLAYER");
            Console.WriteLine("========================================");

            Hero player = new Hero("Рыцарь");
            Dragon boss = new Dragon("Балаур");
            Random rnd = new Random();

            while (player.IsAlive && boss.IsAlive)
            {
                player.DisplayStatus();
                boss.DisplayStatus();

                Console.WriteLine("\nВЫБЕРИТЕ ДЕЙСТВИЕ:");
                Console.WriteLine("1. Атака (10 NRG) | 2. Выпить зелье | 3. Отдохнуть (+20 NRG)");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        player.Attack(boss);
                        break;
                    case "2":
                        if (player.Potions > 0)
                        {
                            new HealthPotion().Use(player);
                            player.Potions--;
                        }
                        else Console.WriteLine("❌ Зелья закончились!");
                        break;
                    case "3":
                        player.Energy += 20;
                        if (player.Energy > 50) player.Energy = 50;
                        Console.WriteLine("💤 Вы перевели дух и восстановили энергию.");
                        break;
                    default:
                        Console.WriteLine("🤔 Вы замешкались и пропустили ход...");
                        break;
                }

                
                if (rnd.Next(1, 101) <= 10)
                {
                    player.Potions++;
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("🎁 О чудо! Вы нашли завалявшееся зелье на земле!");
                    Console.ResetColor();
                }

                
                if (boss.IsAlive)
                {
                    Thread.Sleep(800);
                    boss.Attack(player);
                }
            }

            
            Console.Clear();
            if (player.IsAlive)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("****************************************");
                Console.WriteLine("   ПОБЕДА! ДРАКОН ПОВЕРЖЕН!");
                Console.WriteLine("   У вас осталось " + player.Health + " HP");
                Console.WriteLine("****************************************");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("========================================");
                Console.WriteLine("   ВЫ ПАЛИ В БОЮ...");
                Console.WriteLine("   Мир поглотит тьма.");
                Console.WriteLine("========================================");
            }
            Console.ResetColor();
            Console.WriteLine("\nНажмите клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

