/*
 * Chapter 1, Exercise 1: Functions
 * 
 * This is a simple program that demonstrates the use of functions in C#. It simulates the process of making an omelette for breakfast.
 */


/*
 * Version #1
 */

// A Functional Breakfast Version

Console.WriteLine("Mixing the ingredients");
Console.WriteLine("Pouring the mixture into a frying pan");
Console.WriteLine("Cooking the first side");
Console.WriteLine("Flipping it!");
Console.WriteLine("Cooking the other side\n");
string omelette = "a tasty omelette";

Console.WriteLine(omelette);

/*
 * Version #2
 */

// A Functional Breakfast Version

Console.WriteLine("Mixing the ingredients");
Console.WriteLine("Pouring the mixture into a frying pan");
Console.WriteLine("Cooking the first side");
Console.WriteLine("Flipping it!");
Console.WriteLine("Cooking the other side\n");
string omelette1 = "a tasty omelette";

Console.WriteLine("Mixing the ingredients");
Console.WriteLine("Pouring the mixture into a frying pan");
Console.WriteLine("Cooking the first side");
Console.WriteLine("Flipping it!");
Console.WriteLine("Cooking the other side\n");
string omelette2 = "a tasty omelette";

Console.WriteLine(omelette1);
Console.WriteLine(omelette2);

/*
 * Version #3
 */

// A Functional Breakfast Version

// Declare variables before using them
string barron_breakfast = MakeOmelette();
string olivia_breakfast = MakeOmelette();

string MakeOmelette()
{
    Console.WriteLine("Mixing the ingredients");
    Console.WriteLine("Pouring the mixture into a frying pan");
    Console.WriteLine("Cooking the first side");
    Console.WriteLine("Flipping it!");
    Console.WriteLine("Cooking the other side\n");
    string omelette = "a tasty omelette";
    return omelette;
}

Console.WriteLine($"Barron is having {barron_breakfast}\n");
Console.WriteLine($"Olivia is having {olivia_breakfast}\n");
