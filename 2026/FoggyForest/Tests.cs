using NUnit.Framework;

namespace FoggyForest;

[TestFixture]
public class Tests
{
    [TestCase("#...#\n.....\n.....\n.....\n#...#", 1)]
    [TestCase("#..#\n.##.\n.##.\n#..#", 2)]
    [TestCase("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    public void Returns_correct_number_of_squares(string input, int expectedResult)
    {
        Assert.That(Program.CalculateSquares(input), Is.EqualTo(expectedResult));
    }

    [Test]
    public void Part1()
    {
        var input = File.ReadAllText("input.txt");

        var result = Program.CalculateSquares(input);
        
        Console.WriteLine(result);
        
        Assert.Pass();
    }
}