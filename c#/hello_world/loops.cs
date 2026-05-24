//ExploreIF();
//loops();
//for1();
//nested();
challenge();

void ExploreIF()
{

    int a = 6;
    int b = 6;
    if ((a + b > 10) && (a == b))
    {
        Console.WriteLine("The answer is greater than 10.");
        Console.WriteLine("And the first number is equal to the second");
    }
    else
    {
        Console.WriteLine("The answer is not greater than 10.");
        Console.WriteLine("Or the first number is not equal to the seconds");
    }
    int c = 4;
    if ((a + b + c > 10) || (a > b))
    {
        Console.WriteLine("The anser is greater than 10 ");
        Console.WriteLine("Or the first number is greater than the second");
    }
    else
    {
        Console.WriteLine("The answer is not greater than 10");
        Console.WriteLine("And the first numer is not greater than the seconds");
    }      
} 

void loops()
{
int counter = 0;
while (counter < 10)
{
    Console.WriteLine($"The counter is {counter}");
    counter++;
}
}

void for1()
{
    for(int counter = 0; counter < 10; counter++)
    {
        Console.WriteLine($"Counter is {counter}");
    }
}

void nested()
{
    for (int row = 1; row < 10; row++)
    {
        Console.WriteLine($"The row is {row}");
    }

    for (char column = 'a'; column < 'k'; column++)
    {
        Console.WriteLine($"The column is {column}"); 
    }

    for (int row = 1; row < 11; row++)
    {
       for (char column = 'a'; column < 'k'; column++){
        Console.WriteLine($"The cell is ({row}, {column})"); 
    }
    }
    
}

void challenge()
{
    int sum = 0;
    for (int i = 1; i < 21; i++)
    {
        if (i % 3 == 0)
        {
            sum += i;
            Console.WriteLine($"When i is {i}, the sum is {sum}.");
        }
    }
    

}