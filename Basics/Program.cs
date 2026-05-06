using System;
using System.Collections.Generic;

Console.WriteLine("C# Syntax Basics: variables, collections, methods, and control flow.");

string firstName = "Assignment";
string lastName = "Student";
int year = 2026;
decimal hourlyRate = 42.50m;
bool isLearning = true;

Console.WriteLine($"Hello, {GetDisplayName(firstName, lastName)}!");
Console.WriteLine($"Year: {year}, hourly rate: {hourlyRate:C}, learning active: {isLearning}");

int[] numbers = { 2, 4, 6, 8, 10 };
var squares = new List<int>();
foreach (int number in numbers)
{
    squares.Add(number * number);
}

Console.WriteLine("Number squares: " + string.Join(", ", squares));

var fruits = new List<string> { "apple", "banana", "cherry" };
fruits.Add("date");
Console.WriteLine("Fruits list:");
for (int index = 0; index < fruits.Count; index++)
{
    Console.WriteLine($"  {index + 1}. {ToTitleCase(fruits[index])}");
}

if (hourlyRate > 40)
{
    Console.WriteLine("This is a high-value development rate.");
}
else
{
    Console.WriteLine("This is a normal development rate.");
}

static string GetDisplayName(string firstName, string lastName) =>
    $"{ToTitleCase(firstName)} {ToTitleCase(lastName)}";

static string ToTitleCase(string input) =>
    string.IsNullOrWhiteSpace(input) ? input : char.ToUpperInvariant(input[0]) + input[1..].ToLowerInvariant();
