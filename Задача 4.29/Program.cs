
Console.Write("Введите двузначное число: ");
double m = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число a: ");
double a = Convert.ToDouble(Console.ReadLine());

double o;
o = m / 10;
double f = Math.Round(o, 0);
double u;
u = m % 10;
double g = Math.Round(u, 0);

double i;
i = f + g;
double j = Math.Round(i, 0);
double s;
s = j % 3;
double k = Math.Round(s, 0);
double l;
l = j % a;
double x = Math.Round(l, 0);

if (k == 0)
{
    Console.WriteLine($"Число кратно 3.");
}
else if (x == 0)
{
    Console.WriteLine($"Число кратно а.");
}
else if (x != 0 & k != 0)
{
    Console.WriteLine($"Всё не то.");
}