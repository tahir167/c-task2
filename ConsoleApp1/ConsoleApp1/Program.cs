//int a = 4;
//int b = 25;
//int c = 20;
//    if (a>b &&a>c)
//	{
//	Console.WriteLine(a);
//	}else if (b>c && b > a)
//{
//	Console.WriteLine(b);
//}
//else if (c>a && c > b) {  Console.WriteLine(c); }


//int temperature = 100;
//if (temperature <0)
//{
//    Console.WriteLine(" freeze weather");
//}
//else if (temperature>=0 && temperature <=15)
//{
//    Console.WriteLine("cold weather");
//}
//else if (temperature >=16 && temperature <=30)
//{
//    Console.WriteLine("Normal");
//}
//else if (temperature >30)
//{
//    Console.WriteLine("hot weather");
//}


int x = -4;
int y = -5;

if (x >0 && y < 0)
{
    Console.WriteLine("x musbetdir ve y menfidir");
}

else if (y > 0 && x < 0)
{
    Console.WriteLine("y musbetdir ve x menfidir");
}
else if (x>0 && y > 0)
{
    Console.WriteLine("her ikisi musbetdir");

}
else if (x<0 && y < 0)
{
    Console.WriteLine("her ikisi menfidir ");
}