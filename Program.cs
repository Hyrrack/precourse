using System;

Console.Write("What is your name? ");
var name = Console.ReadLine()!;

Console.Write("When does that course start? ");
var dateInput = Console.ReadLine()!;

if (DateTime.TryParse(dateInput, out DateTime date))
{
  var greeting = Greet(name, date);

  Console.WriteLine(greeting);
}
else
{
  Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
}

﻿static string Greet(string namePassedIn, DateTime datePassedIN)
{
  DateTime today = DateTime.Today;
  TimeSpan daysUntil = datePassedIN - today;
  return "Welcome to SALT, " + namePassedIn + "\nAs of today, there are " + daysUntil.Days + " days left until the course starts";
}
