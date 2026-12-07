var result =
    File.ReadAllLines("input.txt")
        .GroupBy(input => int.Parse(input), input => int.Parse(input),
            (key, values) => new KeyValuePair<int, IEnumerable<int>>(key, values))
        .OrderByDescending(pair => pair.Value.Count())
        .Take(3)
        .Aggregate(1, (accumulator, current) => accumulator * current.Key);

Console.WriteLine(result);