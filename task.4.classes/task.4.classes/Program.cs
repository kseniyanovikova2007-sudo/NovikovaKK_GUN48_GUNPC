using System;

namespace HomeWork
{
    public class Unit
    {
        private float _health;

        public string Name { get; }
        public float Health => _health;
        public int Damage { get; }
        public float Armor { get; }

        public Unit() : this("Unknown Unit")
        {
        }

        public Unit(string name)
        {
            Name = name;
            Damage = 5;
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
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Unit defaultUnit = new Unit();
            Unit customUnit = new Unit("Warrior");

            Console.WriteLine($"{defaultUnit.Name}: RealHealth = {defaultUnit.GetRealHealth()}");
            Console.WriteLine($"{customUnit.Name}: RealHealth = {customUnit.GetRealHealth()}");

            bool isDead = customUnit.SetDamage(50f);
            Console.WriteLine($"After damage: Health = {customUnit.Health}, IsDead = {isDead}");
        }
    }
}
