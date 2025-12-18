using System.Linq.Expressions;
Console.WriteLine("введите a");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите b");
int b = Convert.ToInt32(Console.ReadLine());

try
{
    int s = a / b;
    Console.WriteLine(s);
   
}
catch(DivideByZeroException)
{
    if (b == 0)
    {
        Console.WriteLine("ошибка при делении на 0");
    }
    else if (a == 0 && b == 0)
    {
        Console.WriteLine("деление 0 на 0");
    }
}
