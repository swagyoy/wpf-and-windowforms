using System.ComponentModel.Design;
Console.Write("год: ");
int a = Convert.ToInt32(Console.ReadLine());
Console.Write("месяц: ");
int m = Convert.ToInt32(Console.ReadLine());
Console.Write("день: ");
int d = Convert.ToInt32(Console.ReadLine());
int w;
int n = 0;

if (m > 0 && n <= 12 && a > 0 && d > 0 && d <= 31);
{
    int r = a / 100;
    int z = a % 100;

    if (n <= 2)
    {
        n += 12;
        z--;
    }

    w = (d + 13 + (m + 1) / 5 + z + z / 4 + r / 4 - 2 * r) % 7;
    Console.Write("день недели: ");
    if (w == 0)
    {
        Console.WriteLine("суббота");
    }
    else if (w == 1)
    {
        Console.WriteLine("воскресенье");
    }
    else if (w == 2)
    {
        Console.WriteLine("понедельник");
    }
    else if (w == 3)
    {
        Console.WriteLine("вторник");
    }
    else if (w == 4)
    {
        Console.WriteLine("среда");
    }
    else if (w == 5)
    {
        Console.WriteLine("четверг");
    }
    else if (w == 6)
    {
        Console.WriteLine("пятница");
    }
}

else
{
    Console.WriteLine("введена некорректная дата.");
}
