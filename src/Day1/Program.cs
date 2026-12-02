

Console.WriteLine("Day one");

string[] numberCodes = File.ReadAllLines("input.txt");
var Gizmos = numberCodes.GroupBy(x => x)
    .Select(nc => new { Namn= nc.Key, Antal = nc.Count()})
    .OrderDescending();

foreach(var gizmo in Gizmos)
{
    Console.WriteLine(gizmo);
}
