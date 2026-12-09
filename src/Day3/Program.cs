
Console.WriteLine("Day three");

//////////////////////////////////////////////
/////////           Part 1         ///////////
//////////////////////////////////////////////

string[] input = File.ReadAllLines("input.txt");
foreach(string row in input)
{
    Console.WriteLine(row);
}

//Har samma kolumn eller samma rad ska vi skapa upp en ny att minnas.
//Vi ska även brancha sub kvadrater för kunna räkna alla korrekt 
