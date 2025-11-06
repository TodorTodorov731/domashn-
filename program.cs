using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ти си Тодор и ставаш сутрин за училище.");

        Console.WriteLine("Будилникът звъни. Ставаш ли веднага? (да/не):");
        string wakeUp = Console.ReadLine();

        if (wakeUp == "да")
        {
            Console.WriteLine("Ставаш навреме и имаш време да се приготвиш.");
        }
        else
        {
            Console.WriteLine("Заспиваш още малко и закъсняваш.");
        }

        Console.WriteLine("Закусваш ли преди да излезеш? (да/не):");
        string breakfast = Console.ReadLine();

        if (breakfast == "да")
        {
            Console.WriteLine("Имаш енергия за деня.");
        }
        else
        {
            Console.WriteLine("Отиваш гладен и си изморен.");
        }

        Console.WriteLine("Отиваш пеша или с автобус? (пеша/автобус):");
        string travel = Console.ReadLine();

        if (travel == "пеша")
        {
            Console.WriteLine("Правиш малко разходка.");
        }
        else
        {
            Console.WriteLine("Стигаш по-бързо, но нямаш движение.");
        }

        Console.WriteLine("В час слушаш ли учителя? (да/не):");
        string listen = Console.ReadLine();

        if (listen == "да")
        {
            Console.WriteLine("Научаваш нещо и се справяш добре.");
        }
        else
        {
            Console.WriteLine("После ще трябва да учиш повече сам.");
        }

        Console.WriteLine("Край на историята.");
    }
}
