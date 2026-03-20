Console.WriteLine("== Tiny Calculator ==");

Console.Write("Erster Operand: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Zweiter Operand: ");
int b = int.Parse(Console.ReadLine());
Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
if (b  == 0)
{
    Console.WriteLine($"{a} / {b} = undefiniert");
}
else
{
    Console.WriteLine($"{a} / {b} = {a / b}");
}
    
