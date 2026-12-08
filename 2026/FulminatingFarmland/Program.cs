using System.Text;

namespace FulminatingFarmland;

internal static class Program
{
    private static readonly char[] OrderedInstructions = ['r', 'o', 'y', 'g', 'b', 'v'];
    
    internal static int CalculateInstructionDistance(string instructionSet)
    {
        var distance = 0;
        for (var index = 0; index < instructionSet.Trim().Length; index++)
        {
            var newInstruction = instructionSet[index];
            if (index is 0)
            {
                if (newInstruction == 'r')
                {
                    distance += OrderedInstructions.Length;
                };
    
                distance += OrderedInstructions.IndexOf(newInstruction);

                continue;
            }

            var currentInstruction = instructionSet[index - 1];
            if (OrderedInstructions.IndexOf(currentInstruction) < OrderedInstructions.IndexOf(newInstruction))
            {
                distance += (OrderedInstructions.IndexOf(newInstruction) - OrderedInstructions.IndexOf(currentInstruction));
            }
            else if (OrderedInstructions.IndexOf(currentInstruction) > OrderedInstructions.IndexOf(newInstruction))
            {
                distance +=  OrderedInstructions.Length - (OrderedInstructions.IndexOf(currentInstruction) - OrderedInstructions.IndexOf(newInstruction));
            }
            else
            {
                distance += OrderedInstructions.Length;
            }
        }

        return distance;
    }

    internal static int CalculateMaximumDistance(string instructionSet)
    {
        var usableInstructions = instructionSet
            .Select(instruction => instruction)
            .ToList();

        var reprogrammedInstructions = new StringBuilder();

        foreach (var _ in instructionSet)
        {
            if (usableInstructions.Remove('r'))
            {
                reprogrammedInstructions.Append('r');
                continue;
            }
            else if (usableInstructions.Remove('v'))
            {
                reprogrammedInstructions.Append('v');
                continue;
            }
            else if (usableInstructions.Remove('b'))
            {
                reprogrammedInstructions.Append('b');
                continue;
            }
            else if (usableInstructions.Remove('g'))
            {
                reprogrammedInstructions.Append('g');
                continue;
            }
            else if (usableInstructions.Remove('y'))
            {
                reprogrammedInstructions.Append('y');
                continue;
            }
            else if (usableInstructions.Remove('o'))
            {
                reprogrammedInstructions.Append('o');
                continue;
            }
        }

        var value = reprogrammedInstructions.ToString();
        Console.WriteLine(value);

        return CalculateInstructionDistance(value);
    }
}