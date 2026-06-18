int a = Convert.ToInt32(Console.ReadLine());
int b = Convert.ToInt32(Console.ReadLine());
int res = a % b;

if (res == 0 && res % 2 == 0)
{
    Console.WriteLine("результат частности одного на другое четное");
}
else
{
    Console.WriteLine("результат деления одного числа на другое - не четное число");
}