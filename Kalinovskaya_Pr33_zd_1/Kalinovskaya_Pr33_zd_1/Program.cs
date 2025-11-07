Console.Write("Введите количество рыбаков и через пробел, введите сколько рыб в продаже: ");
string[] input = Console.ReadLine().Split(' ');
int k = Convert.ToInt32(input[0]);
int n = Convert.ToInt32(input[1]);
int rezult = (n / k);
Console.WriteLine(rezult);