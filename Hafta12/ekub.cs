using System;
					
public class Program
{
	public static void Main()
	{
		static int EkubRekursiv(int a, int b)
{
 if (b == 0) return a;
 return EkubRekursiv(b, a % b);
}
static int EkubIterativ(int a, int b)
{
 while (b != 0)
 {
 int vaqtinchalik = b;
 b = a % b;
 a = vaqtinchalik;
 }
 return a;
}
Console.WriteLine(EkubRekursiv(128, 162)); //
Console.WriteLine(EkubIterativ(128, 162)); //
	}
}
