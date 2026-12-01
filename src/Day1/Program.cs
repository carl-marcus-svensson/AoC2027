Console.WriteLine("Day one");

StreamReader inputStream = new("input.txt");
var line = inputStream.ReadLine();

Console.WriteLine(line);

while(line != null)
{
    line = inputStream.ReadLine();
    Console.WriteLine(line);
}

inputStream.Close();