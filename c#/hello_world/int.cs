// workwithinegers();
OrderPrecedence();

void workwithinegers()

{
    int a = 500;
    int b = 10;
    int c = a + b;

    Console.WriteLine($"{c}");
    Console.WriteLine($"a + b is {a+b}");
    Console.WriteLine($"a * b is {a*b}");
    Console.WriteLine($"a / b is {a/b}");


}

void OrderPrecedence()

{
    int a = 7; 
    int b = 4; 
    int c = 3; 
    int d = (a + b) / c; 
    int e = (a + b) % c;
    Console.WriteLine($"quotient: {d}"); 
    Console.WriteLine($"remainder: {e}");

    int max = int.MaxValue;
    int min = int.MinValue;

    Console.WriteLine($"The range of integers is {min} to {max}");

    int what = max + 3; 
    Console.WriteLine($"An example of overflow: {what}");

    double a1 = 19;
    double b1 = 23;
    double c1 = 8;
    double d1 = ( a1 + b1) / c1;
    Console.WriteLine(d1);

    double max1 = double.MaxValue;
    double min1 = double.MinValue;
    Console.WriteLine($"The range of double is {min1} to {max1}");
   
    double third = 1.0/3.0;
    Console.WriteLine($"1/3 is {third}");

    decimal max2 = decimal.MaxValue;
    decimal min2 = decimal.MinValue;
    Console.WriteLine($"The range of decimal is {min2} to {max2}");

    double a2 = 1.0; 
    double b2 = 3.0; 
    Console.WriteLine(a2 / b2); 
    decimal c2 = 1.0M; 
    decimal d2 = 3.0M; 
    Console.WriteLine(c2 / d2);
}



