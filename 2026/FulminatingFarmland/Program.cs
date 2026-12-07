var instructions = File.ReadAllText("input.txt");

char[] orderedInstructions = ['r', 'o', 'y', 'g', 'b', 'v'];

var distance = 0;
for (var index = 0; index < instructions.Trim().Length; index++)
{
    var newInstruction = instructions[index];
    if (index is 0)
    {
        if (newInstruction == 'r') continue;
    
        distance += orderedInstructions.IndexOf(newInstruction);

        continue;
    }

    var currentInstruction = instructions[index - 1];
    if (orderedInstructions.IndexOf(currentInstruction) < orderedInstructions.IndexOf(newInstruction))
    {
        distance += (orderedInstructions.IndexOf(newInstruction) - orderedInstructions.IndexOf(currentInstruction));
    }
    else if (orderedInstructions.IndexOf(currentInstruction) > orderedInstructions.IndexOf(newInstruction))
    {
        distance +=  orderedInstructions.Length - (orderedInstructions.IndexOf(currentInstruction) - orderedInstructions.IndexOf(newInstruction));
    }
    else
    {
        distance += orderedInstructions.Length;
    }
}

Console.WriteLine(distance);