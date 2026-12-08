namespace FoggyForest;

public static class Program
{
    public static int CalculateSquares(string input)
    {
        var rows = input.Split('\n', StringSplitOptions.TrimEntries);

        HashSet<Coordinates> trees = [];
        for (var i = 0; i < rows.Length; i++)
        {
            for (var j = 0; j < rows[i].Length; j++)
            {
                if (rows[i][j] == '#')
                {
                    trees.Add(new Coordinates(i, j));
                }
            }
        }

        // Anchor each square at its top-left tree, then try every side length
        // and check that the other three corners are trees too.
        var count = 0;
        foreach (var (row, column) in trees)
        {
            for (var side = 1; row + side < rows.Length && column + side < rows[row].Length; side++)
            {
                if (trees.Contains(new Coordinates(row, column + side))
                    && trees.Contains(new Coordinates(row + side, column))
                    && trees.Contains(new Coordinates(row + side, column + side)))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private record Coordinates(int Row, int Column);
}
