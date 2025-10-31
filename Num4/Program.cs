
long max = 0;
for (long i = 100; i <= 999; i++)
{
    for (long j = 100; j <= 999; j++)
    {
        long sum = i * j;
        if (sas(sum) && sum > max)
        {
            max = sum;
        }
    }
}
Console.WriteLine("Максимальный палиндром: " + max);
bool sas(long sum)
{
    string a = sum.ToString();
    char[] chars = a.ToCharArray();
    Array.Reverse(chars);
    string revers = new string(chars);
    return revers == a;
}