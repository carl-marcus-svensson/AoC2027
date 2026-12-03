

using System.IO.Pipelines;

Console.WriteLine("Day one");

string[] numberCodes = File.ReadAllLines("input.txt");
var Gizmos = numberCodes.GroupBy(number => number)
    .Select(nc => new { Nr= nc.Key, Antal = nc.Count()})
    .OrderByDescending(number => number.Antal);

var topGizmos = Gizmos.Take(3);
int total = 1; 
foreach(var gizmo in topGizmos)
{
    total *= int.Parse(gizmo.Nr);
}
Console.WriteLine(total);
