var pt = (X: 1, Y: 20);
var slope = (double)pt.Y / (double)pt.X ;

Point pt3 = new Point(1, 1);
var pt4 = pt3 with {Y = 10};
Console.WriteLine($"the two points are {pt3} and {pt4}");

double sloperesult = pt4.Slope();
Console.WriteLine($"the slopf of {pt4} is {sloperesult}");


public record struct Point(int X, int Y)
{
    public double Slope() => (double)Y / (double)X;
}
