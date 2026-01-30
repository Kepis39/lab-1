//Вариант 64 наследование от абстрактных классов
Console.Write("Введите ширину паралелепипид:");
double width = double.Parse(Console.ReadLine()!);
Console.Write("Введите длину паралелепипид:");
double length = double.Parse(Console.ReadLine()!);
Console.Write("Введите высоту паралелепипид:");
double height = double.Parse(Console.ReadLine()!);
Parallelepiped parallelepiped = new Parallelepiped(width, height, length);
Console.WriteLine(parallelepiped);

Console.Write("Введите радиус:");
double radius = double.Parse(Console.ReadLine()!);
Ball ball = new Ball(radius);
Console.WriteLine(ball);
abstract class Body
{
    public abstract double SurfaceArea();
    public abstract double Volume();
}
class Parallelepiped : Body
{
    private double width;
    private double height;
    private double length;

    public double Width
    {
        get { return width; }
        set { if (value > 0) width = value; }
    }
    public double Height
    {
        get { return height; }
        set { if (value > 0) height = value; }
    }
    public double Lenght
    {
        get { return length; }
        set { if (value > 0) length = value; }
    }
    public Parallelepiped(double width, double height, double length)
    {
        this.width = width;
        this.height = height;
        this.length = length;
    }
    public override double SurfaceArea() => 2 * (length * width + length * height + width + height);
    public override double Volume() => length * width * height;
    public override string? ToString()
    {
        return $"Прямоугольник длиной {length} , шириной {width} и высотой {height} имеет площадь поверхности " +
        $"{SurfaceArea():F2}"   + $"Прямоугольник длиной {length} , шириной {width} и высотой {height} имеет объем " +
        $"{Volume():F2}";
    }
}
class Ball : Body
{
    private double radius;

    public double Radius
    {
        get { return radius; }
        set { if (value > 0) radius = value; }

    }
    public Ball(double radius)
    {
        this.radius = radius;
    }
    public override double SurfaceArea() => 4 * Math.PI * Math.Pow(radius, 2);
    public override double Volume() => (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
    public override string? ToString()
    {
        return $"шар с радиусом {radius} имеет площадь поверхности " +
        $"{SurfaceArea():F2}" + $"шар с радиусом {radius} имеет объем " +
        $"{Volume():F2}";
    }
}