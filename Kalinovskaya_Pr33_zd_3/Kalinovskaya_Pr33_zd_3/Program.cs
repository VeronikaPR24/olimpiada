Console.Write("Введите количество учеников = ");
int n = Convert.ToInt32(Console.ReadLine());
int totalBalls = 2 * n;
int[] diameters = new int[totalBalls];
Console.WriteLine($"Введите диаметры шаров:");
for (int i = 0; i < totalBalls; i++)
{
    Console.Write($"Шар {i + 1}: ");
    diameters[i] = int.Parse(Console.ReadLine());
}
Array.Sort(diameters);
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Снеговик {i + 1}: {diameters[i]}, {diameters[i + n]}");
}