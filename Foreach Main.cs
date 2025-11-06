using System.Runtime.CompilerServices;
using static System.Console;

/*
string[] names = { "Rowena", "Robin", "Bao" };
foreach (string name in names)
{
    WriteLine(name);
}
*/

/*
int[] inventory = { 200, 450, 700, 175, 250 };
int sum = 0;
int bin = 0;
foreach (int items in inventory)
{
    sum += items;
    bin++;
   WriteLine($"Bin {bin} = {items} items (Running total: {sum})");
}
WriteLine($"We have {sum} items in inventory.");
*/

WriteLine("Enter a First Name: ");
string firstName = ReadLine() ?? "";
WriteLine("Enter a Second Name: ");
string secondName = ReadLine() ?? "";
WriteLine("Enter a Third Name: ");
string thirdName = ReadLine() ?? "";
string[] names = { firstName, secondName, thirdName };
WriteLine("Here are the names you entered:");
foreach (string name in names)
{
    WriteLine(name);
}