using System.IO.Pipelines;
using Day2;

Console.WriteLine("Day two");

//////////////////////////////////////////////
/////////           Part 1         ///////////
//////////////////////////////////////////////

string[] input = File.ReadAllLines("input.txt");
char[] instructions = input[0].ToArray();
int postion = Field.MesureStepsFromInstructions(instructions);
Console.WriteLine(postion);

//////////////////////////////////////////////
/////////           Part 2         ///////////
//////////////////////////////////////////////

char[] longestInstructions = Field.GetFurthestScenarioFromInstructions(instructions);
int newInstructionPosition = Field.MesureStepsFromInstructions(longestInstructions);
Console.WriteLine(newInstructionPosition);


