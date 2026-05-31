

List<int> fibon = [1,1];

Console.WriteLine($"Fibon length is {fibon.Count}");

var previous  = fibon[fibon.Count - 1];
var previous2 = fibon[fibon.Count - 2];

//for (int i = 1; i <19; i++)
while (fibon.Count < 20)
{
    previous  = fibon[fibon.Count - 1];
    previous2 = fibon[fibon.Count - 2];
    fibon.Add(previous + previous2);
}

foreach (var item in fibon)
{
    Console.WriteLine(item);
}