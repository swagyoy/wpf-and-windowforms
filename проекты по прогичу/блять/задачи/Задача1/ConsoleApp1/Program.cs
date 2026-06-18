int a = 25;
int b = 20;
int c = 15;
int d = 0;

if (a + b < 0)
{
    d = 0;
}
else if (a - c < 0)
{
    d = 0;
}
else if (b - a < 0)
{
    d = 0;
}
else if (b -c < 0)
{
    d = 0;
}
else if (c - a < 0)
{
    d = 0;
}
else if (c - b < 0)
{
    d = 0;
}
else if (a - b > 0)
{
    d += b;
}
else if (a - c > 0)
{
    d += c;
}
else if (b - a > 0)
{
    d += a;
}
else if (b - c > 0)
{
    d += c;
}
else if (c - a > 0)
{
    d += a;
}
else if (c - b > 0)
{
    d += b;
}

Console.WriteLine($"в итоге лимонада - {d}");
Console.WriteLine($"яблок - {a - b}");
Console.WriteLine($"груш - {b -= b}");
Console.WriteLine($"лимонов - {c}");