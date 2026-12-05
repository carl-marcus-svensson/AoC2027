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

    private static int TakeNextStep(int position, char step, Dictionary<int, char> currentField)
    {
        char currentColor = currentField[position];
        int currentColorWaypoint = (int)Enum.Parse<ColorWaypointOrder>(currentColor.ToString());
        int stepWaypoint = (int)Enum.Parse<ColorWaypointOrder>(step.ToString());

        int stepsToAdd = currentColor == step ? 6 : Math.Abs(currentColorWaypoint - stepWaypoint);
        
        return position + stepsToAdd;
    }

    private static Dictionary<int, char> GenerateFieldFromInstructions(char[] instructions)
    {
        Dictionary<int, char> currentField = [];
        for (int step = 0; step < instructions.Length; step++)
        {
            var color = (ColorWaypointOrder)(step % 6);
            currentField.Add(step, color.ToString()[0]);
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
