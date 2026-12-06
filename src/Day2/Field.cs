using System.Runtime.CompilerServices;

namespace Day2;

public class Field
{
    public static int MesureStepsFromInstructions(char[] instructions)
    {
        int position = 0;
        var currentField = GenerateFieldFromInstructions(instructions);
        foreach(char step in instructions)
        {
            position = TakeNextStep(position, step, currentField);
        }
        return position;
    }

    public static char[] GetFurthestScenarioFromInstructions(char[] instructions)
    {
        var instructionCounter = new Dictionary<string, int> //intentionally flipped from original layot
        {
            ["r"] = 0,
            ["v"] = 0,
            ["b"] = 0,
            ["g"] = 0,
            ["y"] = 0,
            ["o"] = 0
  
        };

        foreach (char instruction in instructions)
        {
            instructionCounter[instruction.ToString()]++;
        }

        char[] newInstructions = new char[instructions.Length];
        int index = 0;

        foreach (var counter in instructionCounter)
        {
            Console.WriteLine($"{counter.Key} {counter.Value}");
            for (int i = 0; i < counter.Value; i++)
            {
                newInstructions[index] = counter.Key[0];
                index++;
            }
        }

        return newInstructions;
    }

    private static int TakeNextStep(int position, char step, Dictionary<int, char> currentField)
    {
        char currentColor = currentField[position];
        int currentColorWaypoint = (int)Enum.Parse<ColorWaypointOrder>(currentColor.ToString());
        int stepWaypoint = (int)Enum.Parse<ColorWaypointOrder>(step.ToString());

        int stepsToAdd = currentColor == step ? 6 : stepWaypoint - currentColorWaypoint;
        if (stepsToAdd < 0){
            stepsToAdd += 6;
        } //adjust for one iteration of the layout

        Console.WriteLine($"position: {position} - At {currentColor} - step to: {step}");
        Console.WriteLine($"steps to add: {stepsToAdd}");
        return position + stepsToAdd;
    }

    private static Dictionary<int, char> GenerateFieldFromInstructions(char[] instructions)
    {
        Dictionary<int, char> currentField = [];
        for (int step = 0; step < instructions.Length * 6; step++)
        {
            var color = (ColorWaypointOrder)(step % 6);
            currentField.Add(step, color.ToString()[0]);
        }
        foreach(var i in currentField)
        {
            Console.WriteLine($"{i.Key}:{i.Value}");
        }
        return currentField;
    }

    public enum ColorWaypointOrder
    {
        r, //Red
        o, //Orange
        y, //Yellow
        g, //Green
        b, //Blue
        v //Violet
    }

}
