Console.Write("Введите количество слов = ");
int n = int.Parse(Console.ReadLine());
if(1 > n || n > 20)
{
    Console.WriteLine("Ведите корректное число");
    return;
}
for(int i = 0; i < n; i++)
{
    Console.Write("Введите слово: ");
    string text = Console.ReadLine();
    string upperText = text.ToUpper();
    char[] chars = upperText.ToCharArray();
    Array.Reverse(chars);
    string newText = new string(chars);
    if(upperText == newText)
    {
        Console.WriteLine("YES");
    }
    else
    {
        Console.WriteLine("NO");
    }
}