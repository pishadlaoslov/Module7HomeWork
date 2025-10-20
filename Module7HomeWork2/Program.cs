using System;

namespace TemplateMethodBeverages
{
    public abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            BrewOrSteep();
            PourInCup();
            if (CustomerWantsCondiments())
                AddCondiments();
        }

        protected void BoilWater() => Console.WriteLine("Кипячение воды");
        protected abstract void BrewOrSteep();
        protected void PourInCup() => Console.WriteLine("Наливание в чашку");
        protected abstract void AddCondiments();

        protected virtual bool CustomerWantsCondiments()
        {
            while (true)
            {
                Console.Write("Добавить добавки? (y/n): ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                    continue;
                }
                input = input.Trim().ToLowerInvariant();
                if (input == "y" || input == "yes") return true;
                if (input == "n" || input == "no") return false;
                Console.WriteLine("Допустимые ответы: 'y'/'yes' или 'n'/'no'.");
            }
        }
    }

    public class Tea : Beverage
    {
        protected override void BrewOrSteep() => Console.WriteLine("Заваривание чая в течение 3 минут");
        protected override void AddCondiments() => Console.WriteLine("Добавление лимона и меда");
    }

    public class Coffee : Beverage
    {
        protected override void BrewOrSteep() => Console.WriteLine("Заваривание кофе (эспрессо)");
        protected override void AddCondiments() => Console.WriteLine("Добавление сахара и молока");

        protected override bool CustomerWantsCondiments()
        {
            Console.Write("Вы хотите добавить сахар и молоко в кофе? (y/n): ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return false;
            input = input.Trim().ToLowerInvariant();
            return input == "y" || input == "yes";
        }
    }

    public class HotChocolate : Beverage
    {
        protected override void BrewOrSteep() => Console.WriteLine("Растворение какао-порошка в горячем молоке");
        protected override void AddCondiments() => Console.WriteLine("Добавление взбитых сливок и шоколадной стружки");

        protected override bool CustomerWantsCondiments()
        {
            while (true)
            {
                Console.Write("Добавить взбитые сливки и шоколадную стружку? (y/n): ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Некорректный ввод. Попробуйте снова.");
                    continue;
                }
                input = input.Trim().ToLowerInvariant();
                if (input == "y" || input == "yes") return true;
                if (input == "n" || input == "no") return false;
                Console.WriteLine("Допустимые ответы: 'y'/'yes' или 'n'/'no'.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- Приготовление чая ---");
            Beverage tea = new Tea();
            tea.PrepareRecipe();

            Console.WriteLine();
            Console.WriteLine("--- Приготовление кофе ---");
            Beverage coffee = new Coffee();
            coffee.PrepareRecipe();

            Console.WriteLine();
            Console.WriteLine("--- Приготовление горячего шоколада ---");
            Beverage hotChoc = new HotChocolate();
            hotChoc.PrepareRecipe();

            Console.WriteLine();
            Console.WriteLine("Демонстрация завершена.");
        }
    }
}
