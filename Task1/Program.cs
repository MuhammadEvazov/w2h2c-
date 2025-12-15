using Task1;


System.Console.Write($"width = ");
int width = Convert.ToInt32(Console.ReadLine());

System.Console.Write($"height = ");
int height = Convert.ToInt32(Console.ReadLine());

System.Console.Write($"color = ");
string color = Console.ReadLine();

Rectangle rectangle1 = new Rectangle()
{
    Width = width,
    Height = height,
    Color = color
};

System.Console.WriteLine($"Arrea = {rectangle1.GetArea()}");
System.Console.WriteLine($"Perimeter = {rectangle1.GetPerimeter()}");