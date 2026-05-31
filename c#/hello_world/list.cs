
List<string> names = ["<name>", "Ana", "Felipe"];

//Console.WriteLine();
names.Add("yanjun");
names.Add("qingyu");
names.Remove("Felipe");

foreach (var name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}!");
}

Console.WriteLine($"My name is {names[0]}.");

Console.WriteLine($"The lish has {names.Count} people in it");

var index = names.IndexOf("Ana");
if (index == -1)
{
    Console.WriteLine($"When an item is not found, IndexOf returns {index}");
}
else
{
    Console.WriteLine($"The name {names[index]} is at index {index}");
}

index = names.IndexOf("Not Found");
if (index == -1)
{
    Console.WriteLine($"When an item is not found, IndexOf returns {index}");
}
else
{
    Console.WriteLine($"When an item is not found, IndexOf returns {index}");
}

names.Sort();
foreach (var name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}!");
    Console.WriteLine($"The last item is {names[names.Count-1]}");
}
