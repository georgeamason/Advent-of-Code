using NUnit.Framework;
using NUnit.Framework.Internal;

namespace FulminatingFarmland;

[TestFixture]
public class Tests
{
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    [TestCase("obbvb", 16)]
    public void Calculate_distance_returns_correctly(string instructionSet, int expectedDistance)
    {
        var result = Program.CalculateInstructionDistance(instructionSet);
        
        Assert.That(result, Is.EqualTo(expectedDistance));
    }

    [Test]
    public void Part1()
    {
        var instructionSet = File.ReadAllText("input.txt");
        
        var result = Program.CalculateInstructionDistance(instructionSet);
        
        Console.WriteLine(result);
        
        Assert.Pass();
    }
    
    [TestCase("vrvbvg", 33)]
    [TestCase("groovyyoyo", 55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void Calculate_maximum_distance_returns_correctly(string instructionSet, int expectedDistance)
    {
        var result = Program.CalculateMaximumDistance(instructionSet);
        
        Assert.That(result, Is.EqualTo(expectedDistance));
    }
    
    [Test]
    public void Part2()
    {
        var instructionSet = File.ReadAllText("input.txt");
        
        var result = Program.CalculateMaximumDistance(instructionSet);
        
        Console.WriteLine(result);
        
        Assert.Pass();
    }
}