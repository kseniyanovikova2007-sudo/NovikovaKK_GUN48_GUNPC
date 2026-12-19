using System;

namespace HomeWork
{
    public struct Interval
    {
        private Random _random;

        public float Min { get; }
        public float Max { get; }

        public float Get => (float)(Min + _random.NextDouble() * (Max - Min));

        public Interval(int minValue, int maxValue)
        {
            _random = new Random();

            if (minValue > maxValue)
            {
                Console.WriteLine("Некорректные входные данные: minValue больше maxValue.");
                int temp = minValue;
                minValue = maxValue;
                maxValue = temp;
            }

            if (minValue < 0)
            {
                Console.WriteLine("Некорректные входные данные: minValue меньше 0.");
                minValue = 0;
            }

            if (maxValue < 0)
            {
                Console.WriteLine("Некорректные входные данные: maxValue меньше 0.");
                maxValue = 0;
            }

            if (minValue == maxValue)
            {
                Console.WriteLine("Некорректные входные данные: границы интервала равны.");
                maxValue += 10;
            }

            Min = minValue;
            Max = maxValue;
        }
    }

    public class Unit
    {
        private float _health;

        public string Name { get; }
        public float Health => _health;
        public Interval Damage { get; }
        public float Armor { get; }

        public Unit() : this("Unknown Unit")
        {
        }

        public Unit(string name) : this(name, 0, 5)
        {
        }

        public Unit(string name, int minDamage, int maxDamage)
        {
            Name = name;
            Damage = new Interval(minDamage, maxDamage);
            Armor = 0.6f;
            _health = 100f;
        }

        public float GetRealHealth()
        {
            return Health * (1f + Armor);
        }

        public bool SetDamage(float value)
        {
            _health = Health - value * Armor;
            return Health <= 0f;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public class Weapon
    {
        public string Name { get; }
        public Interval Damage { get; }
        public float Durability { get; private set; }

        public Weapon(string name) : this(name, 1, 10)
        {
        }

        public Weapon(string name, int minDamage, int maxDamage)
        {
            Name = name;
            Damage = new Interval(minDamage, maxDamage);
            Durability = 1f;
        }

        public float GetDamage()
        {
            return Damage.Get;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public struct Room
    {
        public Unit Unit;
        public Weapon Weapon;

        public Room(Unit unit, Weapon weapon)
        {
            Unit = unit;
            Weapon = weapon;
        }
    }

    public class Dungeon
    {
        private Room[] _rooms;

        public Dungeon()
        {
            _rooms = new Room[]
            {
                new Room(new Unit("Goblin", 1, 5), new Weapon("Rusty Dagger", 2, 6)),
                new Room(new Unit("Skeleton", 3, 8), new Weapon("Bone Bow", 4, 10)),
                new Room(new Unit("Orc", 5, 12), new Weapon("Heavy Club", 8, 15))
            };
        }

        public void ShowRooms()
        {
            for (int i = 0; i < _rooms.Length; i++)
            {
                var room = _rooms[i];
                Console.WriteLine("Unit of room " + room.Unit);
                Console.WriteLine("Weapon of room " + room.Weapon);
                Console.WriteLine("-");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Dungeon dungeon = new Dungeon();
            dungeon.ShowRooms();
        }
    }
}
