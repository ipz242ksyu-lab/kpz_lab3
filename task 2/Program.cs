using System;

namespace Lab2_Decorator
{
    public interface IHero
    {
        string GetDescription();
        int GetStrength();
    }

    public class Warrior : IHero
    {
        public string GetDescription() => "Воїн";
        public int GetStrength() => 15;
    }

    public class Mage : IHero
    {
        public string GetDescription() => "Маг";
        public int GetStrength() => 5;
    }

    public class Paladin : IHero
    {
        public string GetDescription() => "Паладин";
        public int GetStrength() => 12;
    }

    public abstract class InventoryDecorator : IHero
    {
        protected IHero _hero;

        public InventoryDecorator(IHero hero)
        {
            _hero = hero;
        }

        public virtual string GetDescription() => _hero.GetDescription();
        public virtual int GetStrength() => _hero.GetStrength();
    }
    public class Sword : InventoryDecorator
    {
        public Sword(IHero hero) : base(hero) { }

        public override string GetDescription() => _hero.GetDescription() + ", зі сталевим мечем";
        public override int GetStrength() => _hero.GetStrength() + 10;
    }
    public class Armor : InventoryDecorator
    {
        public Armor(IHero hero) : base(hero) { }

        public override string GetDescription() => _hero.GetDescription() + ", у важкій броні";
        public override int GetStrength() => _hero.GetStrength() + 5;
    }
    public class MagicRing : InventoryDecorator
    {
        public MagicRing(IHero hero) : base(hero) { }

        public override string GetDescription() => _hero.GetDescription() + ", з магічним кільцем";
        public override int GetStrength() => _hero.GetStrength() + 20;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== RPG Гра: Шаблон Декоратор ===\n");

            IHero myWarrior = new Warrior();
            Console.WriteLine($"Початковий стан: {myWarrior.GetDescription()} (Сила: {myWarrior.GetStrength()})");

            myWarrior = new Sword(myWarrior);
            myWarrior = new Armor(myWarrior);

            Console.WriteLine($"Після екіпірування: {myWarrior.GetDescription()} (Сила: {myWarrior.GetStrength()})");

            Console.WriteLine("\n---------------------------\n");

            IHero myMage = new Mage();
            myMage = new MagicRing(myMage);
            myMage = new MagicRing(myMage);
            myMage = new Sword(myMage);

            Console.WriteLine($"Фінальний стан мага: {myMage.GetDescription()} (Сила: {myMage.GetStrength()})");

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}