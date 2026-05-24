using System.Data.SqlTypes;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security.Principal;

var pt = (X: 1, Y: 20);
var slope = (double)pt.Y / (double)pt.X ;
Console.WriteLine($"A line from the origin to the point {pt} has a slope of {slope}.");

pt.X = pt.X + 5;
Console.WriteLine($"pt.x now is {pt.X}");

var pt2 = pt with {Y = 100};
Console.WriteLine($"pt2 is {pt2}");

var sub = (A: 0, B: 1);
sub = pt;
Console.WriteLine($"sub is {sub}");

var nameData = (Name: "Morning observation", Temp: 17, WindowsAccountType:4);
var person = (firstname:" ", lastname:"");
var order = (Product: "guitar", Style: "triangle", quality: 500, unitprice: 0.1m);
