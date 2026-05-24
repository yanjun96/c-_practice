using System;
namespace tourofsharp;

class program
{
    static void Main()
    {
        string aFriend = "Bill";
        Console.WriteLine("Hello " + aFriend);
        aFriend = "Maira"; 
        Console.WriteLine($"The name {aFriend} has {aFriend.Length} letters.");

        string greeting = "    Hello world      ";
        Console.WriteLine($"[{greeting}]"); 

        string trimmedGreeting = greeting.TrimStart(); 
        Console.WriteLine($"[{trimmedGreeting}]");

        trimmedGreeting = greeting.TrimEnd(); 
        Console.WriteLine($"[{trimmedGreeting}]");

        trimmedGreeting = greeting.Trim();
        Console.WriteLine($"[{trimmedGreeting}]");

        string sayhello = "Hello World";
        Console.WriteLine(sayhello);
        sayhello = sayhello.Replace("Hello","Fuck");
        Console.WriteLine(sayhello);

        Console.WriteLine(sayhello.ToUpper());
        Console.WriteLine(sayhello.ToLower());

        string lyric = "you say goodbye and I say hello";
        Console.WriteLine(lyric.Contains("goodbye"));
        Console.WriteLine(lyric.Contains("fuck"));


        string songLyrics = "You say goodbye, and I say hello";
        Console.WriteLine(songLyrics.StartsWith("You")); 
        Console.WriteLine(songLyrics.StartsWith("goodbye"));  
        Console.WriteLine(songLyrics.EndsWith("hello")); 
        Console.WriteLine(songLyrics.EndsWith("goodbye"));

    }

}

